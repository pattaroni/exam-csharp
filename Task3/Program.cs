using System;
using System.Globalization;

namespace Task3
{
    class Program
    {
        // Конвертація: сума множиться на курс
        static double ConvertCurrency(double amount, double rate)
        {
            return amount * rate;
        }

        // Зчитування додатного числа з перевіркою вводу
        static double ReadPositiveNumber(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (input != null)
                {
                    input = input.Replace(',', '.');
                }

                double value;
                bool ok = double.TryParse(input, NumberStyles.Any,
                                          CultureInfo.InvariantCulture, out value);
                if (ok && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Помилка: потрібно ввести додатне число.");
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Конвертер валют ===");

            double amount = ReadPositiveNumber("Введіть суму грошей: ");
            double rate = ReadPositiveNumber("Введіть курс конвертації: ");

            double result = ConvertCurrency(amount, rate);

            Console.WriteLine();
            Console.WriteLine("Сума: " + amount.ToString("F2"));
            Console.WriteLine("Курс: " + rate.ToString("F4"));
            Console.WriteLine("Результат конвертації: " + result.ToString("F2"));
        }
    }
}
