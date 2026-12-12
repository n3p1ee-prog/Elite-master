using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EliteGalactic.Models
{
    public class Missle : GameObject
    {
        public const float MissleWidth = 16;
        public const float MissleHeight = 20;

        public int Damage { get; set; }
        public float Speed { get; set; }
        public bool IsActive { get; set; }
        public bool IsFromEnemy { get; private set; }

        public Missle(float x, float y, bool isFromEnemy = false)
            : base(x, y, MissleWidth, MissleHeight)
        {
            Damage = 1;
            Speed = 500f;
            IsActive = true;
            IsFromEnemy = isFromEnemy;
        }

        public override void Update(float deltaTime)
        {
            if (IsFromEnemy)
            {
                Y += Speed * deltaTime; // вражеская ракета летит вниз

                if (Y > 600f) // улетела за нижний край экрана
                {
                    IsActive = false;
                }
            }
            else
            {
                Y -= Speed * deltaTime;

                if (Y + Height < 0) // пуля улетела за экран
                {
                    IsActive = false; // снаряд ВСЁ
                }
            }
        }
    }
}
