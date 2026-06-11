using Core;
using States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Tank
{
    internal class BotTank : BaseTank
    {
        public BotTank(Vector2 position, Vector2 direction) : base(position, direction)
        {
            Updater.FixedUpdateInvoker += Update;
            TanksState.GetInstance().AddTankToState(this);
        }

        private void Move()
        {
            List<Vector2> emptyCells = new List<Vector2>();
            if (IsWalkable(position + direction))
            {
                emptyCells.Add(position + direction);
            }
            if (IsWalkable(position + RotateOn90(direction, true)))
            {
                emptyCells.Add(position + RotateOn90(direction, true));
            }
            if (IsWalkable(position + RotateOn90(direction, false)))
            {
                emptyCells.Add(position + RotateOn90(direction, false));
            }
            if (emptyCells.Count != 0)
            {
                Random random = new Random();
                Vector2 nextCell = emptyCells[random.Next(emptyCells.Count)];
                direction = nextCell - position;
            }
            else
            {
                direction = new Vector2(-direction[0], -direction[1]);
            }
            position += direction;
        }


        public override void TakeDamage(int damage)
        {
            hp -= damage;
            if (hp <= 0)
            {
                TanksState.GetInstance().DeleteTank(this);
                Delete();
            }
        }

        public override void Update()
        {
            Move();

            Vector2 currPos = position;

            bool running = true;

            while (running)
            {
                if (!MapState.GetInstance().IsValiable((int)(currPos)[0], (int)(currPos)[1]) || MapState.GetInstance().GetCell(currPos).name == "wall")
                {
                    running = false;
                }
                else if (TanksState.GetInstance().IsTank(currPos) && TanksState.GetInstance().TankOnCell(currPos).IsPlayerUnit)
                {
                    Shoot();
                    running = false;
                }
                currPos += direction;
            }
        }
    }
}
