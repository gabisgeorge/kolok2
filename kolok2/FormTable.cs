using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace kolok2
{
    public partial class FormTable : Form
    {
        private List<Game> games = new List<Game>();

        public FormTable()
        {
            InitializeComponent();
        }

        private void FormTable_Load(object sender, EventArgs e)
        {
            games = DataStorage.Load();

            if (games.Count == 0)
            {
                games.Add(CreateDemoGame());
                DataStorage.Save(games);
            }

            ShowAllData();
        }


        private Game CreateDemoGame()
        {
            var game = new Game("Подземелья дракона");
            game.AddEnemy(new Character("Гоблин", 50, 15, Character.CharacterClass.Rogue));
            game.AddEnemy(new Character("Орк", 200, 30, Character.CharacterClass.Warrior));
            game.AddEnemy(new Character("Скелет", 80, 20, Character.CharacterClass.Mage));
            game.AddEnemy(new Character("Тёмный жрец", 120, 25, Character.CharacterClass.Necromancer));
            return game;
        }

        private void ShowAllData()
        {
            // Левая таблица — игры
            dataGridViewGames.DataSource = null;
            dataGridViewGames.DataSource = games.Select(g => new
            {
                Название = g.Name,
                Врагов = g.Enemies.Count
            }).ToList();

            // Правая таблица — все персонажи
            dataGridViewCharacters.DataSource = null;
            dataGridViewCharacters.DataSource = games
                .SelectMany(g => g.Enemies.Select(c => new
                {
                    Игра = g.Name,
                    Имя = c.Name,
                    Класс = c.Class.ToString(),
                    HP = c.HP,
                    Атака = c.Attack
                }))
                .ToList();
        }
    }
}