using System;

namespace Task4
{
    class Player : IPlayable, IRecodable
    {
        private string name;

        public Player(string name)
        {
            this.name = name;
        }

        // Методи інтерфейсу IPlayable
        public void Play()
        {
            Console.WriteLine(name + ": відтворення запущено");
        }

        void IPlayable.Pause()
        {
            Console.WriteLine(name + ": відтворення на паузі");
        }

        void IPlayable.Stop()
        {
            Console.WriteLine(name + ": відтворення зупинено");
        }

        // Методи інтерфейсу IRecodable
        public void Record()
        {
            Console.WriteLine(name + ": запис розпочато");
        }

        void IRecodable.Pause()
        {
            Console.WriteLine(name + ": запис на паузі");
        }

        void IRecodable.Stop()
        {
            Console.WriteLine(name + ": запис зупинено");
        }
    }
}
