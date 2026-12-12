using EliteGalactic.Controllers;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace EliteGalactic.Views
{
    public class Shop : Form
    {
        // цены улучшений в очках
        private const int TripleShotPrice = 50;
        private const int ExtraHealthPrice = 30;

        private Label totalScoreLabel;
        private Button tripleShotButton;
        private Button extraHealthButton;

        public Shop()
        {
            Text = "Магазин";
            ClientSize = new Size(600, 420);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.Black;

            var titleLabel = new Label
            {
                Text = "Магазин",
                Font = new Font("Arial", 28, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(600, 60),
                Location = new Point(0, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(titleLabel);

            totalScoreLabel = new Label
            {
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.Yellow,
                AutoSize = false,
                Size = new Size(600, 30),
                Location = new Point(0, 90),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(totalScoreLabel);

            // тройной выстрел
            tripleShotButton = new Button
            {
                Font = new Font("Arial", 12),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(440, 70),
                Location = new Point(80, 150)
            };
            tripleShotButton.Click += TripleShotButton_Click;
            Controls.Add(tripleShotButton);

            // HP
            extraHealthButton = new Button
            {
                Font = new Font("Arial", 12),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(40, 40, 40),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(440, 70),
                Location = new Point(80, 240)
            };
            extraHealthButton.Click += ExtraHealthButton_Click;
            Controls.Add(extraHealthButton);

            var backButton = new Button
            {
                Text = "Назад",
                Font = new Font("Arial", 14),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(60, 60, 60),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(200, 50),
                Location = new Point(200, 340)
            };
            backButton.Click += (sender, e) => Close();
            Controls.Add(backButton);

            RefreshShop();
        }

        // перечитывает очки и перерисовывает состояние кнопок
        private void RefreshShop()
        {
            int total = Score.Load();
            totalScoreLabel.Text = "Всего очков: " + total;

            if (UpgradeStorage.IsTripleShotBought())
            {
                tripleShotButton.Text = "Тройной выстрел - куплено";
                tripleShotButton.Enabled = false;
            }
            else
            {
                tripleShotButton.Text = "Тройной выстрел (" + TripleShotPrice + " очков)";
                tripleShotButton.Enabled = total >= TripleShotPrice;
            }

            if (UpgradeStorage.IsExtraHealthBought())
            {
                extraHealthButton.Text = "Дополнительное HP - куплено";
                extraHealthButton.Enabled = false;
            }
            else
            {
                extraHealthButton.Text = "Дополнительное HP (" + ExtraHealthPrice + " очков)";
                extraHealthButton.Enabled = total >= ExtraHealthPrice;
            }
        }

        private void TripleShotButton_Click(object sender, EventArgs e)
        {
            if (!TrySpend(TripleShotPrice))
            {
                return;
            }

            UpgradeStorage.SetTripleShotBought(true);
            RefreshShop();
        }

        private void ExtraHealthButton_Click(object sender, EventArgs e)
        {
            if (!TrySpend(ExtraHealthPrice))
            {
                return;
            }

            UpgradeStorage.SetExtraHealthBought(true);
            RefreshShop();
        }

        // списывает цену из общего счёта, если очков хватает
        private bool TrySpend(int price)
        {
            var total = Score.Load();

            if (total < price)
            {
                MessageBox.Show("Недостаточно очков!", "Магазин",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // докупка невозможна (защита от повторного нажатия)
            Score.SubtractMoney(price);
            return true;
        }
    }
}
