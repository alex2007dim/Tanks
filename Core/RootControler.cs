using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;
using Input;
using States;
using Tank;

namespace Core
{
    static class RootControler
    {
        static private int botsCount = 1;

        static public void NextLevel()
        {
            botsCount++;
        }

        public static void FirstActivate()
        {
            Game.SetScales(Program.width, Program.height);
            Game.SetSizes(3);
            Game.AddToEvent();

            SpriteRepository.SetSpritesFileNames(new List<string>() { "wall.txt", "empty.txt", "water.txt", "tank.txt", "bullet.txt" });
            SpriteRepository.LoadSpritesFromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets"));
            SpriteRepository.SetSpriteHp(new Dictionary<string, int>() {
                { "wall", 2 },
                { "empty", 0},
                { "water", 0},
                { "tank", 3},
                { "bullet", 1}
            });

            MapState.GetInstance().SetScales(Program.width, Program.height);

            TanksState.GetInstance().AddUpdateToUpdater();

            Activate();
        }

        public static void Activate()
        {
            Random random = new Random();

            MapState.GetInstance().GenerateMap((int)Game.GetScales()[0], (int)Game.GetScales()[1]);

            List<Vector2> emptyCells = MapState.GetInstance().GetEmptyCells().ToList();
            int randIndex = random.Next(emptyCells.Count);

            PlayerTank playerTank = new PlayerTank(emptyCells[randIndex], new Vector2(0, 1));

            TanksState.GetInstance().AddTankToState(playerTank);

            emptyCells.RemoveAt(randIndex);

            for (int i = 0; i < botsCount; i++)
            {
                randIndex = random.Next(emptyCells.Count);
                BotTank tank = new BotTank(emptyCells[randIndex], new Vector2(0, 1));
                TanksState.GetInstance().AddTankToState(tank);

                emptyCells.RemoveAt(randIndex);
            }

            Listener.AddUpdateToEvent();

        }
    }
}
