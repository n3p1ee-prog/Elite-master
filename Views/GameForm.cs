using EliteGalactic.Controllers;
using EliteGalactic.Models;
using EliteGalactic.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace EliteGalactic.Views
{
    public class GameForm : Form, IGameView
    {
        private readonly HashSet<Keys> pressedKeys = new HashSet<Keys>();
        private readonly Stopwatch stopwatch = new Stopwatch();
        private readonly Timer timer = new Timer();
        private int displayedHealth;
        private readonly Image backgroundImage;
        private readonly Image shipImage;
        private readonly Image enemyImage;
        private readonly Font waveFont = new Font("Arial", 16, FontStyle.Bold);
        private readonly Font gameOverFont = new Font("Arial", 48, FontStyle.Bold);
        private readonly Button menuButton;

        public event EventHandler MenuClicked;
        private readonly Image bulletImage;

        private GameController controller;

        public GameController Controller
        {
            get => controller;
            set
            {
                controller = value;
                if (controller != null)
                {
                    displayedHealth = controller.Player.Health;
                    controller.Player.HealthChanged += newHealth =>
                    {
                        displayedHealth = newHealth;
                        Invalidate();
                    };
                }
            }
        }

        public GameForm()
        {
            Text = "Elite Galactic";
            ClientSize = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            DoubleBuffered = true;

            var assetsPath = Path.Combine(Application.StartupPath, "Assets");
            backgroundImage = Image.FromFile(Path.Combine(assetsPath, "background.jpg"));
            shipImage = Image.FromFile(Path.Combine(assetsPath, "Ship.png"));
            enemyImage = Image.FromFile(Path.Combine(assetsPath, "Enemy.png"));
            bulletImage = Image.FromFile(Path.Combine(assetsPath, "Missiles.png"));

            KeyPreview = true;
            KeyDown += GameFormKeyDown;
            KeyUp += GameFormKeyUp;
            Deactivate += GameFormDeactivate;

            timer.Interval = 16;
            timer.Tick += TimerTick;
            timer.Start();
            stopwatch.Start();

            menuButton = new Button
            {
                Text = "В главное меню",
                Font = new Font("Arial", 16),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(240, 50),
                Location = new Point(280, 300),
                TabStop = false,
                Visible = false
            };
            menuButton.Click += MenuButton_Click;
            Controls.Add(menuButton);
        }

        public void Render()
        {
            Invalidate();
        }

        public void ShowGameOver()
        {
            timer.Stop();
            stopwatch.Stop();
            menuButton.Visible = true;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs paint)
        {
            paint.Graphics.DrawImage(backgroundImage, 0, 0, ClientSize.Width, ClientSize.Height);

            var player = Controller.Player;
            paint.Graphics.DrawImage(shipImage, player.X, player.Y, player.Width, player.Height);

            foreach (Enemy enemy in Controller.Enemies)
            {
                paint.Graphics.DrawImage(enemyImage, enemy.X, enemy.Y, enemy.Width, enemy.Height);
            }

            foreach (Missle missle in Controller.Missles)
            {
                paint.Graphics.DrawImage(bulletImage, missle.X, missle.Y, missle.Width, missle.Height);
            }

            var waveText = "Волна:" + Controller.CurrentWave + " из " + GameController.WaveCount;
            paint.Graphics.DrawString(waveText, waveFont, Brushes.White, 10, 10);

            var hp = "Здоровье: " + displayedHealth;
            paint.Graphics.DrawString(hp, waveFont, Brushes.White, 10, 50);

            var score = "Очки: " + Controller.Player.Money;
            paint.Graphics.DrawString(score, waveFont, Brushes.White, 10, 100);

            if (Controller.IsGameOver)
            {
                var centerFormat = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                var gameOverArea = new RectangleF(0, 150, ClientSize.Width, 100);
                paint.Graphics.DrawString("Game Over", gameOverFont, Brushes.White, gameOverArea, centerFormat);

                var savedScoreText = "Очки: " + Score.Load();
                paint.Graphics.DrawString(savedScoreText, waveFont, Brushes.White,
                    new RectangleF(0, 240, ClientSize.Width, 40), centerFormat);
            }

            if (Controller.IsSlowMoActive)
            {
                using (var overlay = new SolidBrush(Color.FromArgb(45, 80, 140, 255)))
                {
                    paint.Graphics.FillRectangle(overlay, 0, 0, ClientSize.Width, ClientSize.Height);
                }
            }
            string slowMoText;
            if (Controller.IsSlowMoActive)
            {
                slowMoText = $"Замедление: {Controller.SlowMoTimeLeft:0.0}с";
            }
            else if (Controller.SlowMoCooldownLeft > 0)
            {
                slowMoText = $"Замедление (Q): {Controller.SlowMoCooldownLeft:0.0}с";
            }
            else
            {
                slowMoText = "Замедление (Q): готово";
            }

            paint.Graphics.DrawString(slowMoText, waveFont, Brushes.Cyan, 10, 145);
        }

        private void MenuButton_Click(object sender, EventArgs click)
        {
            MenuClicked?.Invoke(this, EventArgs.Empty);
        }


        private void TimerTick(object sender, EventArgs key)
        {
            var deltaTime = (float)stopwatch.Elapsed.TotalSeconds;
            stopwatch.Restart();
            Controller.Update(deltaTime);
            Render();
        }

        private void GameFormKeyDown(object sender, KeyEventArgs key)
        {
            if (key.KeyCode == Keys.Q)
            {
                Controller.ActivateSlowMo();
            }

            pressedKeys.Add(key.KeyCode);
            UpdateInput();
        }

        private void GameFormKeyUp(object sender, KeyEventArgs key)
        {
            pressedKeys.Remove(key.KeyCode);
            UpdateInput();
        }

        private void GameFormDeactivate(object sender, EventArgs key)
        {
            pressedKeys.Clear();
            UpdateInput();
        }
        private void UpdateInput()
        {
            UpdateDirection();
            UpdateShooting();
        }
        private void UpdateDirection()
        {
            var directionX = 0;
            var directionY = 0;

            if (pressedKeys.Contains(Keys.A) || pressedKeys.Contains(Keys.Left))
            {
                directionX -= 1;
            }

            if (pressedKeys.Contains(Keys.D) || pressedKeys.Contains(Keys.Right))
            {
                directionX += 1;
            }

            if (pressedKeys.Contains(Keys.W) || pressedKeys.Contains(Keys.Up))
            {
                directionY -= 1;
            }

            if (pressedKeys.Contains(Keys.S) || pressedKeys.Contains(Keys.Down))
            {
                directionY += 1;
            }

            Controller.SetPlayerDirection(directionX, directionY);
        }
        private void UpdateShooting()
        {
            Controller.SetPlayerShooting(pressedKeys.Contains(Keys.Space));
        }
    }
}