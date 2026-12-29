using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok2
{
    internal class Game
    {
        public string Name { get; set; }
        public List<Character> Enemies { get; set; }

        public Game(string name)
        {
            Name = name;
            Enemies = new List<Character>();
        }

        public void AddEnemy(Character enemy)
        {
            Enemies.Add(enemy);
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Игра: {Name}");
            for (int i = 0; i < Enemies.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {Enemies[i]}");
            }
            return sb.ToString().TrimEnd();
        }
    }
}
