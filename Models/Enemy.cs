using System;
using System.Collections.Generic;

namespace EliteGalactic.Models
{
    public class Enemy : Ship
    {
        private static readonly Random random = new Random();
        public int Reward { get; set; }
        public const float DefaultWidth = 54;
        public const float DefaultHeight = 49;
        
        private const int BurstShots = 3;
        private const float ShotDelayMin = 0.2f;   
        private const float ShotDelayMax = 0.6f;
        private const float BurstDelayMin = 2.0f; 
        private const float BurstDelayMax = 5.0f;

        private int shotsLeftInBurst;
        private float shotTimer;
        public Enemy(float x, float y)
            : base(x, y, DefaultWidth, DefaultHeight, 1, 100f)
        {
            Reward = 10;
            shotsLeftInBurst = 0;

            shotTimer = (float)(BurstDelayMin + random.NextDouble() * (BurstDelayMax - BurstDelayMin));
        }

        public override void Update(float deltaTime)
        {
            if (shotTimer > 0)
            {
                shotTimer -= deltaTime;
            }
        }

        // возвращает снаряд, если сейчас время выстрела
        public virtual Missle Shoot()
        {
            if (shotTimer > 0 || IsDestroyed)
            {
                return null;
            }

            var missleX = X + Width / 2 - Missle.MissleWidth / 2;
            var missleY = Y + Height;
            var missle = new Missle(missleX, missleY, isFromEnemy: true);

            if (shotsLeftInBurst <= 0)
            {
                shotsLeftInBurst = BurstShots; 
            }

            shotsLeftInBurst--;

            if (shotsLeftInBurst > 0)
            {
                shotTimer = (float)(ShotDelayMin + random.NextDouble() * (ShotDelayMax - ShotDelayMin));
            }
            else
            {
                shotTimer = (float)(BurstDelayMin + random.NextDouble() * (BurstDelayMax - BurstDelayMin));
            }

            return missle;
        }
        public virtual List<Missle> ShootAll()
        {
            var result = new List<Missle>();
            var missle = Shoot();

            if (missle != null)
            {
                result.Add(missle);
            }

            return result;
        }
    }
}
