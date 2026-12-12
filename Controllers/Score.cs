using System;
using System.IO;

namespace EliteGalactic.Controllers
{
    // Сохраняет и читает очки
    public static class Score
    {
        private static string FilePath =>
            Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),"score.txt");

        public static void AddMoney(int money)
        {
            try
            {
                var babkibabkisukababki = Load() + money;

                File.WriteAllText(FilePath, babkibabkisukababki.ToString());
            }

            catch (Exception)
            {

            }
        }

        // читаем очки, если файла 0
        public static int Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return 0;
                }

                var text = File.ReadAllText(FilePath).Trim();

                if (int.TryParse(text, out int savedMoney))
                {
                    return savedMoney;
                }
            }
            catch (Exception)
            {
            }
            return 0;
        }
        public static void SubtractMoney(int money)
        {
            try
            {
                int total = Load() - money;

                if (total < 0)
                {
                    total = 0;
                }

                File.WriteAllText(FilePath, total.ToString());
            }
            catch (Exception)
            {
            }
        }
    }
}
