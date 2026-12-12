using System;
using System.Collections.Generic;

namespace EliteGalactic.Models
{
    public class Boss : Enemy
    {
        private const float FieldWidth = 800;
        private const float MoveSpeed = 150f;
        private const int LongBurstShots = 6;
        private const float BurstShotInterval = 0.18f;
        private const float BurstCooldown = 2.2f;
        private const float TripleShotOffset = 28f;
        private const float SummonInterval = 7.0f;
        private const int MaxMinionsOnField = 6;

        private int directionX = 1;
        private int bossShotsLeft;
        private float bossShotTimer = 1.2f;
        private float summonTimer = 5.0f;

        public Boss(float x, float y)
            : base(x, y)
        {
            Width = DefaultWidth * 2f;
            Height = DefaultHeight * 2f;
            Health = 50; 
            Reward = 100;
        }

        public override void Update(float deltaTime)
        {
            if (bossShotTimer > 0)
            {
                bossShotTimer -= deltaTime;
            }

            if (summonTimer > 0)
            {
                summonTimer -= deltaTime;
            }

            X += directionX * MoveSpeed * deltaTime;

            if (X <= 0)
            {
                X = 0;
                directionX = 1;
            }
            else if (X >= FieldWidth - Width)
            {
                X = FieldWidth - Width;
                directionX = -1;
            }
        }

        public override List<Missle> ShootAll()
        {
            var missles = new List<Missle>();

            if (bossShotTimer > 0 || IsDestroyed)
            {
                return missles;
            }

            var centerX = X + Width / 2 - Missle.MissleWidth / 2;
            var missleY = Y + Height;

            var leftX = Math.Max(0, centerX - TripleShotOffset);
            var rightX = Math.Min(FieldWidth - Missle.MissleWidth, centerX + TripleShotOffset);

            missles.Add(new Missle(leftX, missleY, isFromEnemy: true));
            missles.Add(new Missle(centerX, missleY, isFromEnemy: true));
            missles.Add(new Missle(rightX, missleY, isFromEnemy: true));

            if (bossShotsLeft <= 0)
            {
                bossShotsLeft = LongBurstShots;
            }

            bossShotsLeft--;
            bossShotTimer = bossShotsLeft > 0 ? BurstShotInterval : BurstCooldown;

            return missles;
        }

        public List<Enemy> TrySummonMinions(int currentEnemyCount)
        {
            var summoned = new List<Enemy>();

            if (summonTimer > 0 || IsDestroyed || currentEnemyCount - 1 >= MaxMinionsOnField)
            {
                return summoned;
            }

            summonTimer = SummonInterval;

            var minionY = Y + Height + 15f;
            var leftMinionX = Math.Max(20f, X - DefaultWidth - 10f);
            var rightMinionX = Math.Min(FieldWidth - DefaultWidth - 20f, X + Width + 10f);

            summoned.Add(new Enemy(leftMinionX, minionY));
            summoned.Add(new Enemy(rightMinionX, minionY));

            return summoned;
        }
    }
}