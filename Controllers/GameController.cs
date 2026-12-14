using System.Collections.Generic;
using EliteGalactic.Models;
using EliteGalactic.Services;
using EliteGalactic.Views;

namespace EliteGalactic.Controllers
{
    public class GameController
    {
        public const int WaveCount = 3;
        private const float FieldWidth = 800;
        private const float FieldHeight = 600;
        private const int EnemyCountEight = 8;
        private const int EnemyCountSix = 6;
        private const float EnemyGap = 40;
        private const float EnemyRowY = 60;
        private const float NextWaveDelay = 1.5f;
        public const int ExtraHealthBonus = 2;
        private const float SlowMoDuration = 3f;
        private const float SlowMoCooldown = 8f;
        private const float SlowMoFactor = 0.3f;
        private readonly IGameView view;
        private bool isPlayerShooting;
        private bool isWaitingNextWave;
        private float nextWaveTimer;
        private float slowMoTimer;
        private float slowMoCooldownTimer;
        public bool IsSlowMoActive => slowMoTimer > 0;
        public float SlowMoTimeLeft => slowMoTimer;
        public float SlowMoCooldownLeft => slowMoCooldownTimer;
        public Player Player { get; private set; }
        public List<Enemy> Enemies { get; private set; }
        public List<Missle> Missles { get; private set; }
        public int CurrentWave { get; private set; }
        public bool IsGameOver { get; private set; }

        public GameController(IGameView view)
        {
            this.view = view;
            Player = new Player((FieldWidth - 65) / 2, FieldHeight - 120);
            Enemies = new List<Enemy>();
            Missles = new List<Missle>();
            CurrentWave = 1;

            Player.HasTripleShot = UpgradeStorage.IsTripleShotBought();

            if (UpgradeStorage.IsExtraHealthBought())
            {
                Player.AddHealth(ExtraHealthBonus);
            }

            CreateEnemyRowEight();
            CreateEnemyRowSix();
        }

        public void Start()
        {
            view.Render();
        }

        public void SetPlayerDirection(float directionX, float directionY)
        {
            Player.SetDirection(directionX, directionY);
        }

        public void SetPlayerShooting(bool isShooting)
        {
            isPlayerShooting = isShooting;
        }
        public void ActivateSlowMo()
        {
            if (IsGameOver || IsSlowMoActive || slowMoCooldownTimer > 0)
            {
                return;
            }

            slowMoTimer = SlowMoDuration;
            slowMoCooldownTimer = SlowMoCooldown;
        }
        public void Update(float deltaTime)
        {
            var newEnemies = new List<Enemy>();

            if (IsGameOver)
            {
                return;
            }

            if (slowMoTimer > 0)
            {
                slowMoTimer = System.Math.Max(0, slowMoTimer - deltaTime);
            }
            else if (slowMoCooldownTimer > 0)
            {
                slowMoCooldownTimer = System.Math.Max(0, slowMoCooldownTimer - deltaTime);
            }

            var worldDelta = IsSlowMoActive ? deltaTime * SlowMoFactor : deltaTime;

            Player.Update(deltaTime);
            KeepPlayerInField();

            if (isPlayerShooting)
            {
                foreach (Missle missle in Player.ShootAll())
                {
                    Missles.Add(missle);
                }
            }
            
            foreach (Enemy enemy in Enemies)
            {
                enemy.Update(deltaTime);

                foreach (Missle enemyMissle in enemy.ShootAll())
                {
                    Missles.Add(enemyMissle);
                }

                if (enemy is Boss boss)
                {
                    newEnemies.AddRange(boss.TrySummonMinions(Enemies.Count + newEnemies.Count));
                }
            }

            if (newEnemies.Count > 0)
            {
                Enemies.AddRange(newEnemies);
            }

            foreach (Missle missle in Missles)
            {
                missle.Update(missle.IsFromEnemy ? worldDelta : deltaTime);
            }

            CheckMissleHits();
            CheckEnemyMissleHitsPlayer();

            Missles.RemoveAll(missle => !missle.IsActive);
            Enemies.RemoveAll(enemy => enemy.IsDestroyed);

            UpdateWaves(deltaTime);
        }

        private void UpdateWaves(float deltaTime)
        {
            if (Enemies.Count > 0)
            {
                return;
            }

            if (CurrentWave >= WaveCount)
            {
                IsGameOver = true;
                Score.AddMoney(Player.Money);
                view.ShowGameOver();
                return;
            }

            if (!isWaitingNextWave)
            {
                isWaitingNextWave = true;
                nextWaveTimer = NextWaveDelay;
                Missles.RemoveAll(missle => missle.IsFromEnemy);
            }

            nextWaveTimer -= deltaTime;

            if (nextWaveTimer <= 0)
            {
                CurrentWave++;

                if (CurrentWave == WaveCount)
                {
                    CreateBoss();
                }
                else
                {
                    CreateEnemyRowEight();
                    CreateEnemyRowSix();
                }

                isWaitingNextWave = false;
            }
        }

       
        private void CreateBoss()
        {
            var x = (FieldWidth - Boss.DefaultWidth * 2f) / 2;
            Enemies.Add(new Boss(x, EnemyRowY));
        }

        private void CreateEnemyRowEight()
        {
            var rowWidth = EnemyCountEight * Enemy.DefaultWidth + (EnemyCountEight - 1) * EnemyGap;
            var startX = (FieldWidth - rowWidth) / 2;

            for (int i = 0; i < EnemyCountEight; i++)
            {
                var x = startX + i * (Enemy.DefaultWidth + EnemyGap);
                Enemies.Add(new Enemy(x, EnemyRowY));
            }
        }

        private void CreateEnemyRowSix()
        {
            var rowWidth = EnemyCountSix * Enemy.DefaultWidth + (EnemyCountSix - 1) * EnemyGap;
            var startX = (FieldWidth - rowWidth) / 2;

            for (int i = 0; i < EnemyCountSix; i++)
            {
                var x = startX + i * (Enemy.DefaultWidth + EnemyGap);
                Enemies.Add(new Enemy(x, EnemyRowY + 80));
            }
        }
        private void CheckMissleHits()
        {
            foreach (Missle missle in Missles)
            {
                if (!missle.IsActive || missle.IsFromEnemy)
                {
                    continue;
                }

                foreach (Enemy enemy in Enemies)
                {
                    if (!missle.IsActive)
                    {
                        break;
                    }

                    if (enemy.IsDestroyed)
                    {
                        continue;
                    }

                    if (missle.Intersects(enemy))
                    {
                        enemy.TakeDamage(missle.Damage);
                        missle.IsActive = false;

                        if (enemy.IsDestroyed)
                        {
                            Player.Money += enemy.Reward;
                        }
                    }
                }
            }
        }

        private void CheckEnemyMissleHitsPlayer()
        {
            foreach (Missle missle in Missles)
            {
                if (!missle.IsActive || !missle.IsFromEnemy)
                {
                    continue;
                }

                // проверка попадания по мне
                if (missle.Intersects(Player))
                {
                    Player.TakeDamage(missle.Damage);
                    missle.IsActive = false;


                    if (Player.IsDestroyed)
                    {
                        IsGameOver = true;
                        view.ShowGameOver();
                    }
                }
            }
        }

        private void KeepPlayerInField()
        {
            if (Player.X < 0)
            {
                Player.X = 0;
            }

            if (Player.Y < 0)
            {
                Player.Y = 0;
            }

            if (Player.X > FieldWidth - Player.Width)
            {
                Player.X = FieldWidth - Player.Width;
            }

            if (Player.Y > FieldHeight - Player.Height)
            {
                Player.Y = FieldHeight - Player.Height;
            }
        }
    }
}