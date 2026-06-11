using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class SpriteRepository
    {
        static private Dictionary<string, char[,]> spriteData = new Dictionary<string, char[,]>();

        static private Dictionary<string, int> spriteHp = new Dictionary<string, int>();

        static private List<string> spritesFileNames;

        static public Dictionary<string, char[,]> GetSpriteData()
        {
            return spriteData;
        }

        static public void SetSpriteHp(Dictionary<string, int> spritesHp)
        {
            spriteHp = spritesHp;
        }

        static public Dictionary<string, int> GetSpriteHp()
        {
            return spriteHp;
        }

        static public void DrawSprite(Vector2 position, string name, bool IsPlayerUnit = false, bool IsCellChaged = true)
        {
            if (IsCellChaged)
            {
                int x = (int)position[0];
                int y = (int)position[1];
                Console.SetCursorPosition(x, y);
                if (name == "wall")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }

                if (name == "water")
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                }
                if (IsPlayerUnit)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }


                for (int i = 0; i < GetSpriteData()[name].GetLength(0); i++)
                {
                    for (int j = 0; j < GetSpriteData()[name].GetLength(1); j++)
                    {
                        Console.SetCursorPosition(x + i, y + j);
                        if (GetSpriteData()[name][i, j] != ' ')
                        {
                            Console.Write(GetSpriteData()[name][i, j]);
                        }
                    }
                }
                Console.ForegroundColor = ConsoleColor.White;
            }
        }


        static public void SetSpritesFileNames(List<string> spritesNames)
        {
            spritesFileNames = spritesNames;
        }

        static private char[,] LoadSpriteFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            if (lines.Length == 0)
                throw new Exception("Файл пуст");

            int height = lines.Length;
            int width = lines[0].Length;

            char[,] data = new char[height, width];

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width && j < lines[i].Length; j++)
                {
                    data[i, j] = lines[i][j];
                }
            }
            return data;
        }

        static public void LoadSpritesFromFile(string pathDirectory)
        {
            string path;

            foreach (string file in spritesFileNames)
            {
                path = Path.Combine(pathDirectory, file);

                if (File.Exists(path))
                {
                    spriteData[Path.GetFileNameWithoutExtension(file)] = LoadSpriteFromFile(path);
                }
                else
                {
                    Console.Error.WriteLine($"Не найден файл {path}");
                }
            }
        }
    }
}
