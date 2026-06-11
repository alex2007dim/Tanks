using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    static class Updater
    {
        public static event Action FixedUpdateInvoker;
        public static event Action FixedDrawUpdateInvoker;
        public static event Action FixedBulletUpdateInvoker;
        public static event Action FPSUpdateInvoker;

        public static void Update()
        {
            FPSUpdateInvoker?.Invoke();
        }

        public static void FixedUpdate()
        {
            FixedUpdateInvoker?.Invoke();
        }
        public static void FixedBulletUpdate()
        {
            FixedBulletUpdateInvoker?.Invoke();
        }
        public static void FixedDrawUpdate()
        {
            FixedDrawUpdateInvoker?.Invoke();
        }
    }
}
