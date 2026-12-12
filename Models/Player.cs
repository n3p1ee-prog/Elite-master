using System;
using System.Collections.Generic;

namespace EliteGalactic.Models
{

    public class Player : Ship
    {
        public int Money { get; set; }
        public bool HasTripleShot { get; set; }
        private float directionX;
        private float directionY;
        private float shootTimer;
        private const float ShootInterval = 0.3f;

        public Player(float x, float y)
            : base(x, y, 50, 50, 3, 400f)
        {
           
        }

        public void SetDirection(float newDirectionX, float newDirectionY)
        {
            directionX = newDirectionX;
            directionY = newDirectionY;
        }

        public override void Update(float deltaTime)
        {
            X += directionX * Speed * deltaTime;
            Y += directionY * Speed * deltaTime;
            if (shootTimer > 0)
            {
                shootTimer -= deltaTime;
            }
        }
        public Missle Shoot()
        {
            if (shootTimer > 0)
            {
                return null;
            }

            shootTimer = ShootInterval;

            var MissleX = X + Width / 2 - Missle.MissleWidth / 2;
            float MissleY = Y - Missle.MissleHeight;

            return new Missle(MissleX, MissleY);
        }
        public List<Missle> ShootAll()
        {
            var missles = new List<Missle>();
            var center = Shoot();

            if (center == null)
            {
                return missles;
            }

            missles.Add(center);

            if (HasTripleShot)
            {
                var sideX1 = Math.Max(0, center.X - 20);
                var sideX2 = Math.Min(800 - Missle.MissleWidth, center.X + 20);

                missles.Add(new Missle(sideX1, center.Y));
                missles.Add(new Missle(sideX2, center.Y));
            }

            return missles;
        }
    }
}
