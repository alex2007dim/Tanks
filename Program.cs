using Core;
using System;
using System.Diagnostics;

namespace Tank
{
    class Program
    {
        public static int height;
        public static int width;
        static float fixedUpdateTime = 0.5f;
        static float fixedBulletUpdateTime = 0.25f;
        static public bool running = true;
        static void Main()
        {
            Console.CursorVisible = false;
            Console.WriteLine("Введите ширину карты");
            string str = Console.ReadLine();
            while (!int.TryParse(str, out width))
            {
                Console.WriteLine("Введите хотя бы число пожалуйста(((");
                str = Console.ReadLine();
            }

            Console.WriteLine("Введите высоту карты");
            str = Console.ReadLine();

            while (!int.TryParse(str, out height))
            {
                Console.WriteLine("Введите хотя бы число пожалуйста(((");
                str = Console.ReadLine();
            }

            RootControler.FirstActivate();

            Console.WriteLine("Урааа, подготовка завершена!");
            Thread.Sleep(1000);

            Console.Clear();

            Stopwatch stopwatch = Stopwatch.StartNew();
            float lastFixedUpdateTime = -fixedUpdateTime;
            float lastBulletUpdateTime = -fixedBulletUpdateTime;

            while (running)
            {
                float currentTime = (float)stopwatch.Elapsed.TotalSeconds;

                Updater.Update();

                if (currentTime >= lastFixedUpdateTime + fixedUpdateTime)
                {
                    lastFixedUpdateTime = currentTime;
                    Updater.FixedUpdate();
                }
                if (currentTime >= lastBulletUpdateTime + fixedBulletUpdateTime)
                {
                    lastBulletUpdateTime = currentTime;
                    Updater.FixedBulletUpdate();
                    if (running)
                    {
                        Updater.FixedDrawUpdate();
                    }
                }

            }
        }
    }
}