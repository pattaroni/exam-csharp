using System;

namespace Task5
{
    class Program
    {
        static string[] monthsUk =
        {
            "Січень", "Лютий", "Березень", "Квітень", "Травень", "Червень",
            "Липень", "Серпень", "Вересень", "Жовтень", "Листопад", "Грудень"
        };
        static string[] monthsEn =
        {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };
        static string[] seasonsUk = { "Зима", "Весна", "Літо", "Осінь" };
        static string[] seasonsEn = { "Winter", "Spring", "Summer", "Autumn" };

        // Число 1..12 -> Month
        static Month GetMonth(int number)
        {
            if (number < 1 || number > 12)
            {
                throw new ArgumentOutOfRangeException("number");
            }
            return (Month)number;
        }

        // Month -> Season
        static Season GetSeason(Month month)
        {
            switch (month)
            {
                case Month.December:
                case Month.January:
                case Month.February:
                    return Season.Winter;
                case Month.March:
                case Month.April:
                case Month.May:
                    return Season.Spring;
                case Month.June:
                case Month.July:
                case Month.August:
                    return Season.Summer;
                default:
                    return Season.Autumn;
            }
        }

        // Назва місяця і сезону вибраною мовою ("uk" або "en")
        static string GetInfo(Month month, string language)
        {
            Season season = GetSeason(month);
            int monthIndex = (int)month - 1;
            int seasonIndex = (int)season;

            if (language == "en")
            {
                string monthName = monthsEn[monthIndex];
                string seasonName = seasonsEn[seasonIndex];
                return "Month: " + monthName + ", season: " + seasonName;
            }
            if (language == "uk")
            {
                string monthName = monthsUk[monthIndex];
                string seasonName = seasonsUk[seasonIndex];
                return "Місяць: " + monthName + ", пора року: " + seasonName;
            }
            return "Невідомий код мови: " + language;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.Write("Введіть номер місяця (1-12, 0 - вихід): ");
                string input = Console.ReadLine();

                int number;
                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                if (number == 0)
                {
                    break;
                }
                if (number < 1 || number > 12)
                {
                    Console.WriteLine("Помилка: номер має бути від 1 до 12.");
                    continue;
                }

                Console.Write("Введіть код мови (uk / en): ");
                string language = Console.ReadLine();
                if (language != null)
                {
                    language = language.Trim().ToLower();
                }

                Month month = GetMonth(number);
                Console.WriteLine(GetInfo(month, language));
                Console.WriteLine();
            }

            Console.WriteLine("Програму завершено.");
        }
    }
}
