using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Bullet;
using Core;
using Input;
using States;

namespace Tank
{
    internal class PlayerTank : BaseTank
    {
        public Vector2 direction = new Vector2(0, 0);

        private Vector2 lastDirection = new Vector2(1, 0);
        public override bool IsPlayerUnit { get => true;}
        public PlayerTank(Vector2 position, Vector2 direction) : base(position, direction)
        {
            hp = 3;
            TanksState.GetInstance().AddTankToState(this);
            Updater.FixedUpdateInvoker += Update;
            Listener.MoveUp += SetUpDirection;
            Listener.MoveDown += SetDownDirection;
            Listener.MoveLeft += SetLeftDirection;
            Listener.MoveRight += SetRightDirection;
            Listener.Space += Shoot;
        }

        public override void Delete()
        {
            Listener.MoveUp -= SetUpDirection;
            Listener.MoveDown -= SetDownDirection;
            Listener.MoveLeft -= SetLeftDirection;
            Listener.MoveRight -= SetRightDirection;
            Listener.Space -= Shoot;
            Updater.FixedUpdateInvoker -= Update;
        }

        public void SetIdleDirection()
        {
            this.direction = new Vector2(0, 0);
        }

        public void SetRightDirection()
        {
            this.direction = new Vector2(1, 0);
            lastDirection = direction;
        }
        public void SetLeftDirection()
        {
            this.direction = new Vector2(-1, 0);
            lastDirection = direction;
        }
        public void SetUpDirection()
        {
            this.direction = new Vector2(0, -1);
            lastDirection = direction;
        }
        public void SetDownDirection()
        {
            this.direction = new Vector2(0, 1);
            lastDirection = direction;
        }

        public override void TakeDamage(int damage)
        {
            hp -= damage;
            if (hp <= 0)
            {
                TanksState.GetInstance().DeleteTank(this);
                Delete();
                Game.GameOver();
            }
        }

        public override void Shoot()
        {
            BulletLogic bullet = new BulletLogic(position, lastDirection, IsPlayerUnit);
            BulletState.GetInstance().AddBulletToState(bullet);
        }


        private void ChangePosition()
        {
            if (TanksState.GetInstance().IsTank(position + direction) || !MapState.GetInstance().IsWalkable(position + direction))
            {
                SetIdleDirection();
                return;
            }
            else
            {
                position += direction;
                SetIdleDirection();
            }
        }

        public override void Update()
        {
            ChangePosition();
        }
    }
}
