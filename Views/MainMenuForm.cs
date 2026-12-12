using EliteGalactic.Controllers;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace EliteGalactic.Views
{
    public class MainMenuForm : Form
    {
        public event EventHandler StartClicked;
        public event EventHandler ShopClicked;
        public event EventHandler ExitClicked;

        private Label titleLabel;
        private Label totalScoreLabel;
        private Button startButton;
        private Button shopButton;
        private Button exitButton;

        public MainMenuForm()
        {
            // Настройки окна
            Text = "Elite Galactic";
            ClientSize = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.Black;

            var bgPath = Path.Combine(Application.StartupPath, "Assets", "menu_background.jpg");
            if (File.Exists(bgPath))
            {
                BackgroundImage = Image.FromFile(bgPath);
                BackgroundImageLayout = ImageLayout.Stretch;
            }
            // Маназин
            shopButton = new Button
            {
                Text = "Магазин",
                Font = new Font("Arial", 16),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                Location = new Point(300, 340)
            };
            shopButton.Click += ShopButton_Click;
            Controls.Add(shopButton);
            // Заголовок
            titleLabel = new Label
            {
                Text = "Elite Galactic",
                Font = new Font("Arial", 36, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(800, 100),
                Location = new Point(0, 100),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(titleLabel);

            totalScoreLabel = new Label
            {
                Text = "Всего очков: " + Score.Load(),
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.Yellow,
                AutoSize = true,
                Location = new Point(10, 10)
            };
            Controls.Add(totalScoreLabel);

            // Кнопка "Начать"
            startButton = new Button
            {
                Text = "Начать",
                Font = new Font("Arial", 16),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                Location = new Point(300, 260)
            };
            startButton.Click += StartButton_Click;
            Controls.Add(startButton);

            // Кнопка "Выйти"
            exitButton = new Button
            {
                Text = "Выйти",
                Font = new Font("Arial", 16),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                Location = new Point(300, 420)
            };
            exitButton.Click += ExitButton_Click;
            Controls.Add(exitButton);
        }
        public void UpdateTotalScore()
        {
            totalScoreLabel.Text = "Всего очков: " + Score.Load();
        }
        private void StartButton_Click(object sender, EventArgs e)
        {
            StartClicked?.Invoke(this, EventArgs.Empty);
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            ExitClicked?.Invoke(this, EventArgs.Empty);
        }
        private void ShopButton_Click(object sender, EventArgs e)
        {
            ShopClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}