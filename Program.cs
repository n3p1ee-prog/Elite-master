using EliteGalactic.Controllers;
using EliteGalactic.Views;
using System;
using System.Windows.Forms;

namespace EliteGalactic
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var menu = new MainMenuForm();
            menu.StartClicked += (sender, e) => StartGame(menu);
            menu.ShopClicked += (sender, e) => OpenShop(menu);
            menu.ExitClicked += (sender, e) => Application.Exit();
            

            Application.Run(menu);
        }
        private static void OpenShop(MainMenuForm menu)
        {
            using (var shop = new Shop())
            {
                shop.ShowDialog(menu);
            }

            menu.UpdateTotalScore();
        }
        private static void StartGame(MainMenuForm menu)
        {
            var form = new GameForm();
            var controller = new GameController(form);
            form.Controller = controller;
            FormClosedEventHandler exitOnClose = (closedSender, closedArgs) => Application.Exit();
            form.FormClosed += exitOnClose;
            form.MenuClicked += (menuSender, menuArgs) =>
            {
                form.FormClosed -= exitOnClose;
                form.Close();
                menu.UpdateTotalScore();
                menu.Show();
            };
            menu.Hide();
            controller.Start();
            form.Show();
        }
    }
}
