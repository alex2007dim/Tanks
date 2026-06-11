using Core;
using MapCell;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;


namespace States
{
    internal class MapState
    {
        static MapState instance;
        private int width = (int)Game.GetScales()[0];
        private int height = (int)Game.GetScales()[1];
        private Cell[,] map;


        public static MapState GetInstance()
        {
            if (instance == null) {
                instance = new MapState();
            }
            return instance;
        }

        public Cell GetCell(Vector2 pos)
        {
            return map[(int)pos[0], (int)pos[1]];
        }

        public void SetScales(int width, int height)
        {
            map = new Cell[width, height];
        }

        public void Clear()
        {
            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    map[i, j] = new Cell(i, j, "wall");
                }
            }
        }

        public void GenerateMap(int width, int height)
        {
            this.width = width;
            this.height = height;

            Random random = new Random();

            Clear();
            
            int currX = random.Next(1, width - 1);
            int currY = random.Next(1, height - 1);

            List<Vector2> openCells = new List<Vector2>() { new Vector2(currX, currY)};
            map[currX, currY].Set("empty");

            while (openCells.Count > 0)
            {
                int randIndex = random.Next(openCells.Count);

                Carve(openCells[randIndex], openCells);
            }

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (map[i, j].name == "wall" && random.Next(4) == 0)
                    {
                        map[i, j].Set("water");
                    }
                }
            }

        }

        public bool IsValiable(int x, int y)
        {
            return x >= 0 && x < width && y >= 0 && y < height;
        }

        private void Carve(Vector2 pos, List<Vector2> openCells)
        {
            int x = (int)pos.X;
            int y = (int)pos.Y;
            if (map[x, y].name == "empty")
            {
                List<Vector2> currCells = new List<Vector2>();
                Vector2 currCell = new Vector2();
                Random random = new Random();

                if (IsWallNotOnBorder(x + 2, y))
                {
                    currCells.Add(new Vector2(x + 2, y));
                }
                if (IsWallNotOnBorder(x - 2, y))
                {
                    currCells.Add(new Vector2(x - 2, y));
                }
                if (IsWallNotOnBorder(x, y + 2))
                {
                    currCells.Add(new Vector2(x, y + 2));
                }
                if (IsWallNotOnBorder(x, y - 2))
                {
                    currCells.Add(new Vector2(x, y - 2));
                }

                if (currCells.Count == 0)
                {
                    openCells.Remove(pos);
                    return;
                }

                currCell = currCells[random.Next(currCells.Count)];

                BuildBridge(x, y, (int)currCell.X, (int)currCell.Y);
                openCells.Add(currCell);
            }
            else
            {
                return;
            }
        }
        private void BuildBridge(int fromX, int fromY, int toX, int toY)
        {
            if (IsValiable(toX, toY) && map[toX, toY].name == "wall" && toX != 0 && toX != width && toY != 0 && toY != height)
            {
                map[(fromX + toX) / 2, (fromY + toY) / 2].Set("empty");
                map[toX, toY].Set("empty");
            }
        }

        private bool IsWallNotOnBorder(int x, int y)
        {
            if (IsValiable(x, y) && map[x, y].name == "wall" && x != 0 && x != width && y != 0 && y != height)
            {
                return true;
            }
            return false;
        }



        public int GetWidth()
        {
            return width;
        }

        public int GetHeight()
        {
            return height;
        }
        public bool IsWalkable(Vector2 position)
        {
            if (!IsValiable((int)position[0], (int)position[1]) || map[(int)position[0], (int)position[1]].name != "empty")
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public HashSet<Vector2> GetEmptyCells()
        {
            HashSet<Vector2> emptyCells = new HashSet<Vector2>();

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if (IsWalkable(new Vector2(i, j)))
                    {
                        emptyCells.Add(new Vector2(i, j));
                    }
                }
            }
            return emptyCells;
        }
        public Cell[,] GetMap()
        {
            return map;
        }
    }
}
