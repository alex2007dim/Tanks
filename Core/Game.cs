using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using System.Runtime.CompilerServices;
using States;
using Tank;
using System.Net.Security;
using Bullet;

namespace Core
{
    static class Game
    {
        private static int width;
        private static int height;
        private static int cellSize;
        private static int level = 1;

        public static void SetSizes(int Size)
        {
            cellSize = Size;
        }
        
        public static void AddToEvent()
        {
            Updater.FixedDrawUpdateInvoker += Update;
        }

        public static void SetScales(int width, int height)
        {
            Game.width = width;
            Game.height = height;
        }

        public static Vector2 GetScales()
        {
            return new Vector2(width, height);
        } 

        static public void GameOver()
        {
            Console.Clear();
            Console.WriteLine("Вы проиграли");
            Thread.Sleep(1000);
            Program.running = false;
        }
        static public void NextLevel()
        {
            Console.Clear();
            level++;
            RootControler.NextLevel();
            Console.WriteLine($"Уровень: {level}");
            var bullets = BulletState.GetInstance().GetBullets();
            for (int i = 0; i < bullets.Count; i++)
            {
                var bullet = bullets[i];
                bullet.Delete();
                bullet = null;
            }
            bullets.Clear();

            HashSet<BaseTank> tanks = TanksState.GetInstance().GetTanks();
            for (int i = 0; i < tanks.Count; i++)
            {
                BaseTank tank = tanks.ElementAt(i);
                tank.Delete();
                tank = null;
            }
            tanks.Clear();



            Thread.Sleep(1000);
            RootControler.Activate();
            Updater.FixedDrawUpdate();
            Thread.Sleep(1000);
        }

        private static void Draw()
        {
            Console.Clear();
            MapState mapInstance = MapState.GetInstance();
            TanksState tanksInstance = TanksState.GetInstance();
            BulletState bulletInstance = BulletState.GetInstance();

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    SpriteRepository.DrawSprite(new Vector2(cellSize * i, cellSize * j), mapInstance.GetMap()[i, j].name);
                    mapInstance.GetMap()[i, j].isChanged = false;
                }
            }

            List<Vector2> bulletPositions = bulletInstance.GetPositions();
            foreach(Vector2 pos in bulletPositions)
            {
                SpriteRepository.DrawSprite(cellSize * pos, "bullet");
            }

            List<BaseTank> tanks = tanksInstance.GetTanks().ToList();
            foreach (BaseTank tank in tanks)
            {
                SpriteRepository.DrawSprite(cellSize * tank.GetPosition(), "tank", IsPlayerUnit: tank.IsPlayerUnit);
            }

        }

        static public void Update()
        {

            Draw();

        }
    }
}
