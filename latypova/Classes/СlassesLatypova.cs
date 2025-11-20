using System;
using System.Collections.Generic;

namespace latypova
{
    public class Team
    {
        public string Country { get; private set; }
        public int MembersCount { get; private set; }
        public int IdTeam { get; private set; }

        public Team(string country, int idTeam, int membersCount = 15)
        {
            Country = country;
            MembersCount = membersCount;
            IdTeam = idTeam;
        }

        public void PrintTeamInfo()
        {
            Console.WriteLine($"Команда: {Country}. Участников: {MembersCount}.");
        }
    }

    public class BigRace
    {
        private List<Team> teams = new List<Team>();
        private List<Game> games = new List<Game>();

        public void AddTeam(Team team)
        {
            teams.Add(team);
        }
        public void AddGame(Game game)
        {
            games.Add(game);
        }

        public void StartGames()
        {
            Console.WriteLine("===================================================");
            Console.WriteLine("=========ДОБРО ПОЖАЛОВАТЬ НА БОЛЬШИЕ ГОНКИ=========");
            Console.WriteLine("===================================================");
            DisplayTeams();
            if (teams.Count != 4)
            {
                Console.WriteLine("Для начало нужно создать 4 команды!");
                return;
            }
            if (games.Count == 0)
            {
                Console.WriteLine("Нет игр для проведения соревнований!");
                return;
            }
            Console.WriteLine($"\nСегодня команды сыграют в {games.Count} игр!");
            for (int i = 0; i < games.Count; i++)
            {
                Console.WriteLine($"\nИГРА {i + 1} ИЗ {games.Count}");
                games[i].Play(teams[0], teams[1], teams[2], teams[3]);
            }
            DisplayFinal();
        }

        private void DisplayTeams()
        {
            Console.WriteLine("\nКоманды-участники");
            foreach(var team in teams)
            {
                team.PrintTeamInfo();
            }
        }

        private void DisplayFinal()
        {
            Console.WriteLine("========================");
            Console.WriteLine("БОЛЬШИЕ ГОНКИ ЗАВЕРШЕНЫ!");
            Console.WriteLine("========================");
            Console.WriteLine("Все команды показали прекрасные результаты!");
            Console.WriteLine($"{teams[0].Country}, {teams[1].Country}, {teams[2].Country} и {teams[3].Country} - все были великолепны!");
            Console.WriteLine("Спасибо за участие и до новых встреч!\n");
        }
    }
}
