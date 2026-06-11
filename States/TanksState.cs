using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Core;
using Tank;

namespace States
{
    internal class TanksState
    {
        private HashSet<BaseTank> tanks = new HashSet<BaseTank>();
        static TanksState instance;

        static public TanksState GetInstance()
        {
            if (instance == null)
            {
                instance = new TanksState();
            }
            return instance;
        }

        public void AddUpdateToUpdater()
        {
            Updater.FixedBulletUpdateInvoker += Update;
        }

        public bool IsTank(Vector2 position)
        {
            if (tanks.Select(u => u.GetPosition()).Contains(position))
            {
                return true;
            }
            return false;
        }

        public BaseTank TankOnCell(Vector2 position)
        {
            return tanks.First(u => u.GetPosition() == position);
        }
        public void AddTankToState(BaseTank tank)
        {
            tanks.Add(tank);
        }
        public void AddTanksToState(HashSet<BaseTank> tanks)
        {
            this.tanks.UnionWith(tanks);
        }
        public HashSet<BaseTank> GetTanks()
        {
            return tanks;
        }

        public void DeleteTank(BaseTank tank)
        {
            tanks.Remove(tank);
        }
        public void Update()
        {
            foreach (var tank in tanks)
            {
                if (!tank.IsPlayerUnit)
                {
                    return;
                }
            }
            Game.NextLevel();
        }
    }
}
