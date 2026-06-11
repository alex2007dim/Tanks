using Bullet;
using Core;
using Tank;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace States
{
    internal class BulletState
    {
        static private BulletState Instance;
        private List<BulletLogic> bullets = new List<BulletLogic>();
        public static BulletState GetInstance()
        {
            if (Instance == null)
            {
                Instance = new BulletState();
            }
            return Instance;
        }

        public List<BulletLogic> GetBullets()
        {
            return bullets;
        }

        public void DeleteBullet(BulletLogic bullet)
        {
            bullets.Remove(bullet);
        }

        public bool IsBullet(Vector2 position)
        {
            if(bullets.Select(u => u.GetPosition()).Any(u => u == position))
            {
                return true;
            }
            return false;
        }

        public BulletLogic GetBullet(Vector2 position)
        {
            return bullets.First(u => u.GetPosition() == position);
        }


        public void AddBulletToState(BulletLogic bullet)
        {
            bullets.Add(bullet);
        }

        public List<Vector2> GetPositions()
        {
            return bullets.Select(u => u.GetPosition()).ToList();
        }
    }
}
