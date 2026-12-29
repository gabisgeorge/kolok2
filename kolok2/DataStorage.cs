using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok2
{
    internal class DataStorage
    {
        private static readonly string FilePath = "games.txt";

        public static List<Game> Load()
        {
            var games = new List<Game>();
            if (!File.Exists(FilePath))
                return games;

            Game current = null;

            foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split('|');
                if (parts.Length == 0) continue;

                if (parts[0] == "GAME" && parts.Length >= 2)
                {
                    current = new Game(parts[1]);
                    games.Add(current);
                }
                else if (parts[0] == "ENEMY" && parts.Length >= 5 && current != null)
                {
                    try
                    {
                        string name = parts[1];
                        int hp = int.Parse(parts[2]);
                        int attack = int.Parse(parts[3]);
                        var cls = (Character.CharacterClass)Enum.Parse(
                            typeof(Character.CharacterClass), parts[4]);

                        current.AddEnemy(new Character(name, hp, attack, cls));
                    }
                    catch
                    {

                    }
                }
            }

            return games;
        }

        public static void Save(List<Game> games)
        {
            var sb = new StringBuilder();

            foreach (Game g in games)
            {
                sb.AppendLine("GAME|" + g.Name);
                foreach (Character c in g.Enemies)
                {
                    sb.AppendLine("ENEMY|" + c.Name + "|" + c.HP + "|" +
                                  c.Attack + "|" + c.Class);
                }
            }

            File.WriteAllText(FilePath, sb.ToString(), Encoding.UTF8);
        }

        public static string GetFilePath() => FilePath;
    }
}
