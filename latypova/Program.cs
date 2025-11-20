using System;

namespace latypova
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создание игры
            BigRace bigrace = new BigRace();
            //Создание команд
            Console.Write("Введите название 1 команды ->  ");
            string t1 = Console.ReadLine();
            Console.Write("Введите название 2 команды ->  ");
            string t2 = Console.ReadLine();
            Console.Write("Введите название 3 команды ->  ");
            string t3 = Console.ReadLine();
            Console.Write("Введите название 4 команды ->  ");
            string t4 = Console.ReadLine();
            Team team1 = new Team(t1, 1);
            Team team2 = new Team(t2, 2);
            Team team3 = new Team(t3, 3);
            Team team4 = new Team(t4, 4);
            //Добалвление команд в шоу
            bigrace.AddTeam(team1);
            bigrace.AddTeam(team2);
            bigrace.AddTeam(team3);
            bigrace.AddTeam(team4);
            //Добваление игр в шоу
            bigrace.AddGame(new BeachGame());
            bigrace.AddGame(new MousetrapGame());
            bigrace.AddGame(new SeaGame());
            bigrace.AddGame(new FishingGame());
            bigrace.AddGame(new PostmenGame());
            bigrace.AddGame(new HillGame());
            bigrace.AddGame(new FormulaOne());

            //ПОШЛО ПОЕХАЛО
            bigrace.StartGames();

        }
    }   
}
