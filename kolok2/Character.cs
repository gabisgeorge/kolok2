using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok2
{
    internal class Character
    {
        public enum CharacterClass
        {
            Mage,        // маг
            Warrior,     // воин
            Rogue,       // ловкач
            Hunter,      // охотник
            Necromancer  // некромант
        }

        public string Name { get; set; }
        public int HP { get; set; }
        public int Attack { get; set; }
        public CharacterClass Class { get; set; }

        public Character(string name, int hp, int attack, CharacterClass characterClass)
        {
            Name = name;
            HP = hp;
            Attack = attack;
            Class = characterClass;
        }

        public void LevelUp()
        {
            HP = (int)Math.Round(HP * 1.20);
            Attack = (int)Math.Round(Attack * 1.15);
        }

        public override string ToString()
        {
            return $"Имя: {Name}, Класс: {Class}, HP: {HP}, Атака: {Attack}";
        }

    }
}
