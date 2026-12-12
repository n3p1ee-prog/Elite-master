using System;
using System.IO;

namespace EliteGalactic.Controllers
{
    // Хранит купленные в магазине улучшения (файл upgrades.txt):
    // строка 1 — куплено ли «Тройной выстрел» (1/0)
    // строка 2 — куплено ли «Дополнительное HP» (1/0)
    public static class UpgradeStorage
    {
        private const string TripleShotKey = "triple_shot";
        private const string ExtraHealthKey = "extra_health";

        private static string FilePath =>
            Path.Combine(Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),"upgrades.txt");

        public static bool IsTripleShotBought()
        {
            return IsBought(TripleShotKey);
        }

        public static bool IsExtraHealthBought()
        {
            return IsBought(ExtraHealthKey);
        }

        public static void SetTripleShotBought(bool value)
        {
            SetFlag(TripleShotKey, value);
        }

        public static void SetExtraHealthBought(bool value)
        {
            SetFlag(ExtraHealthKey, value);
        }

        private static bool IsBought(string key)
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return false;
                }

                foreach (var line in File.ReadAllLines(FilePath))
                {
                    var parts = line.Split('=');

                    if (parts.Length == 2 && parts[0].Trim() == key)
                    {
                        return parts[1].Trim() == "1";
                    }
                }
            }
            catch (Exception)
            {
            }

            return false;
        }

        private static void SetFlag(string key, bool value)
        {
            try
            {
                var flags = new System.Collections.Generic.Dictionary<string, string>
                {
                    { TripleShotKey, IsBought(TripleShotKey) ? "1" : "0" },
                    { ExtraHealthKey, IsBought(ExtraHealthKey) ? "1" : "0" }
                };

                flags[key] = value ? "1" : "0";

                File.WriteAllText(FilePath,
                    TripleShotKey + "=" + flags[TripleShotKey] + Environment.NewLine +
                    ExtraHealthKey + "=" + flags[ExtraHealthKey]);
            }
            catch (Exception)
            {
            }
        }
    }
}
