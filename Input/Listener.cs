using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Input
{
    static class Listener
    {
        public static event Action MoveUp;
        public static event Action MoveDown;
        public static event Action MoveLeft;
        public static event Action MoveRight;
        public static event Action Space;

        public static void AddUpdateToEvent()
        {
            Updater.FPSUpdateInvoker += Update;
        }

        public static void Update()
        {
            ConsoleKeyInfo keyInfo;
            if (Console.KeyAvailable)
            {
                keyInfo = Console.ReadKey();

                switch(keyInfo.Key) {
                    case ConsoleKey.UpArrow:
                        MoveUp?.Invoke();
                        break;
                    case ConsoleKey.DownArrow:
                        MoveDown?.Invoke();
                        break;
                    case ConsoleKey.RightArrow:
                        MoveRight?.Invoke();
                        break;
                    case ConsoleKey.LeftArrow:
                        MoveLeft?.Invoke();
                        break;
                    case ConsoleKey.Spacebar:
                        Space?.Invoke();
                        break;
                }
            }
        }
    }
}
