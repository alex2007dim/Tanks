using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MapCell
{
    public class Cell
    {
        public int hp { get; private set; }

        public string name { get; private set; }

        public bool isChanged { get; set; } = true;

        public Cell(int x, int y, string name)
        {
            this.name = name;
            hp = SpriteRepository.GetSpriteHp()[name];
        }

        public void TakeDamage(int damage)
        {
            this.hp -= damage;
            if (hp <= 0)
            {
                Set("empty");
            }
        }


        public void Set(string name)
        {
            this.name = name;
            hp = SpriteRepository.GetSpriteHp()[name];
            isChanged = true;
        }
    }
}
