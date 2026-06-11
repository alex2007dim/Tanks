using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Core;
using Tank;
using States;

namespace Bullet
{
    internal class BulletLogic
    {
        private Vector2 position;
        private Vector2 direction;
        private bool IsPlayerBullet;

        public BulletLogic(Vector2 position, Vector2 direction, bool isPlayerBullet)
        {
            Updater.FixedBulletUpdateInvoker += Update;
            this.direction = direction;
            this.position = position;
            IsPlayerBullet = isPlayerBullet;
        }

        public Vector2 GetPosition()
        {
            return position;
        }

        public void Delete()
        {
            Updater.FixedBulletUpdateInvoker -= Update;
        }

        public void Update()
        {
            if (!MapState.GetInstance().IsValiable((int)(position + direction)[0], (int)(position + direction)[1]))
            {
                BulletState.GetInstance().DeleteBullet(this);
                Delete();
            }
            else
            {
                if (BulletState.GetInstance().IsBullet(position + direction))
                {
                    BulletState.GetInstance().DeleteBullet(this);
                    BulletState.GetInstance().GetBullet(position + direction).Delete();
                    BulletState.GetInstance().DeleteBullet(BulletState.GetInstance().GetBullet(position + direction));
                    Delete();
                }
                if (TanksState.GetInstance().IsTank(position + direction) && IsPlayerBullet != TanksState.GetInstance().TankOnCell(position + direction).IsPlayerUnit)
                {
                    BulletState.GetInstance().DeleteBullet(this);
                    Delete();
                    TanksState.GetInstance().TankOnCell(position + direction).TakeDamage(1);
                }
                if (MapState.GetInstance().GetCell(position + direction).name == "wall")
                {
                    MapState.GetInstance().GetCell(position + direction).TakeDamage(1);
                    BulletState.GetInstance().DeleteBullet(this);
                    Delete();
                }
                if ((MapState.GetInstance().GetCell(position + direction).name == "water" || MapState.GetInstance().GetCell(position + direction).name == "empty"))
                {
                    position += direction;
                }
            }
        }
    }
}
