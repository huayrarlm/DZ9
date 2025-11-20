using System;

namespace latypova
{
    public abstract class Game
    {
        public string Name { get; protected set; }

        public abstract void Play(Team team1, Team team2, Team team3, Team team4);

    }

    class BeachGame : Game
    {
        public BeachGame()
        {
            Name = "Пляж";
        }
        public override void Play(Team team1, Team team2, Team team3, Team team4)
        {
            Console.WriteLine($"\nНачинается игра: {Name}");
            Console.WriteLine($"Команды: {team1.Country}, {team2.Country}, {team3.Country}, {team4.Country} соревнуются");
            Console.WriteLine("Все команды успешно прошли испытание!\n");
        }
    }
    class MousetrapGame : Game
    {
        public MousetrapGame()
        {
            Name = "Мышеловка";
        }
        public override void Play(Team team1, Team team2, Team team3, Team team4)
        {
            Console.WriteLine($"\nНачинается игра: {Name}");
            Console.WriteLine($"Команды: {team1.Country}, {team2.Country}, {team3.Country}, {team4.Country} соревнуются");
            Console.WriteLine("Все команды успешно прошли испытание!\n");
        }
    }
    class SeaGame : Game
    {
        public SeaGame()
        {
            Name = "Море";
        }
        public override void Play(Team team1, Team team2, Team team3, Team team4)
        {
            Console.WriteLine($"\nНачинается игра: {Name}");
            Console.WriteLine($"Команды: {team1.Country}, {team2.Country}, {team3.Country}, {team4.Country} соревнуются");
            Console.WriteLine("Все команды успешно прошли испытание!\n");
        }
    }
    class FishingGame : Game
    {
        public FishingGame()
        {
            Name = "Рыбалка";
        }
        public override void Play(Team team1, Team team2, Team team3, Team team4)
        {
            Console.WriteLine($"\nНачинается игра: {Name}");
            Console.WriteLine($"Команды: {team1.Country}, {team2.Country}, {team3.Country}, {team4.Country} соревнуются");
            Console.WriteLine("Все команды успешно прошли испытание!\n");
        }
    }
    class PostmenGame : Game
    {
        public PostmenGame()
        {
            Name = "Почтальоны";
        }
        public override void Play(Team team1, Team team2, Team team3, Team team4)
        {
            Console.WriteLine($"\nНачинается игра: {Name}");
            Console.WriteLine($"Команды: {team1.Country}, {team2.Country}, {team3.Country}, {team4.Country} соревнуются");
            Console.WriteLine("Все команды успешно прошли испытание!\n");
        }
    }
    class HillGame : Game
    {
        public HillGame()
        {
            Name = "Горки";
        }
        public override void Play(Team team1, Team team2, Team team3, Team team4)
        {
            Console.WriteLine($"\nНачинается игра: {Name}");
            Console.WriteLine($"Команды: {team1.Country}, {team2.Country}, {team3.Country}, {team4.Country} соревнуются");
            Console.WriteLine("Все команды успешно прошли испытание!\n");
        }
    }
    class FormulaOne : Game
    {
        public FormulaOne()
        {
            Name = "Формула 1";
        }
        public override void Play(Team team1, Team team2, Team team3, Team team4)
        {
            Console.WriteLine($"\nНачинается игра: {Name}");
            Console.WriteLine($"Команды: {team1.Country}, {team2.Country}, {team3.Country}, {team4.Country} соревнуются");
            Console.WriteLine("Все команды успешно прошли испытание!\n");
        }
    }
}
