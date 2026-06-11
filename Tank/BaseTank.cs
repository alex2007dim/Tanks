using Bullet;
using Core;
using Input;
using States;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;


namespace Tank
{
    abstract class BaseTank
    {
        protected Vector2 position;
        protected Vector2 direction;
        virtual public bool IsPlayerUnit { get => false;}
        protected int hp = 3;

        public BaseTank(Vector2 position, Vector2 direction)
        {
            this.position = position;
            this.direction = direction;
        }


        protected Vector2 GetDirection()
        {
            return direction;
        }

        virtual public void Delete()
        {
            Updater.FixedUpdateInvoker -= Update;
        }

        public Vector2 GetPosition()
        {
            return position;
        }
        protected bool IsWalkable(Vector2 position)
        {
            if (!TanksState.GetInstance().IsTank(position) && MapState.GetInstance().IsValiable((int)position[0], (int)position[1]) && MapState.GetInstance().IsWalkable(position))
            {
                return true;
            }
            return false;
        }

        protected Vector2 RotateOn90(Vector2 vector, bool CW)
        {
            if (CW)
            {
                return new Vector2(vector[1], -vector[0]);
            }
            return new Vector2(-vector[1], vector[0]);
        }
        virtual public void Shoot()
        {
            BulletLogic bullet = new BulletLogic(position, direction, IsPlayerUnit);
            BulletState.GetInstance().AddBulletToState(bullet);
        }



        abstract public void TakeDamage(int damage);

        abstract public void Update();
    }
}
