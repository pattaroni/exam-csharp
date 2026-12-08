using System;

namespace Task4
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Player player = new Player("Плеєр");

            Console.WriteLine("=== Демонстрація програвання ===");
            IPlayable playable = player;
            playable.Play();
            playable.Pause();
            playable.Play();
            playable.Stop();

            Console.WriteLine();
            Console.WriteLine("=== Демонстрація запису ===");
            IRecodable recordable = player;
            recordable.Record();
            recordable.Pause();
            recordable.Record();
            recordable.Stop();
        }
    }
}
