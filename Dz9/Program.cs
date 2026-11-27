using System;
using System.Collections.Generic;

interface IGame
{
    string Name { get; }
    void Play(Team team);
}

class Team
{
    public string Country { get; set; }
    public int Players { get; set; }
    public int Points { get; set; }

    public Team(string country, int players)
    {
        Country = country;
        Players = players;
        Points = 0;
    }
}

class Beach : IGame
{
    public string Name { get { return "Пляж"; } }
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + " (" + team.Players + " чел.) проходит игру Пляж");
        team.Points += 1;
    }
}

class Mousetrap : IGame
{
    public string Name { get { return "Мышеловка"; } }
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + " (" + team.Players + " чел.) проходит игру Мышеловка");
        team.Points += 2;
    }
}

class Sea : IGame
{
    public string Name { get { return "Море"; } }
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + " (" + team.Players + " чел.) проходит игру Море");
        team.Points += 2;
    }
}

class Fishing : IGame
{
    public string Name { get { return "Рыбалка"; } }
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + " (" + team.Players + " чел.) проходит игру Рыбалка");
        team.Points += 1;
    }
}

class Postmen : IGame
{
    public string Name { get { return "Почтальоны"; } }
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + " (" + team.Players + " чел.) проходит игру Почтальоны");
        team.Points += 3;
    }
}

class Hill : IGame
{
    public string Name { get { return "Горка"; } }
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + " (" + team.Players + " чел.) проходит игру Горка");
        team.Points += 3;
    }
}

class MyGame : IGame
{
    public string Name { get { return "Лабиринт"; } }
    public void Play(Team team)
    {
        Console.WriteLine(team.Country + " (" + team.Players + " чел.) проходит игру Лабиринт");
        team.Points += 4;
    }
}

class BigRaces
{
    private List<IGame> games;
    private List<Team> teams;

    public BigRaces(List<Team> teams, List<IGame> games)
    {
        this.teams = teams;
        this.games = games;
    }

    public void Start()
    {
        foreach (IGame game in games)
        {
            Console.WriteLine();
            Console.WriteLine("=== Игра: " + game.Name + " ===");
            foreach (Team team in teams)
            {
                game.Play(team);
            }
        }

        Console.WriteLine();
        Console.WriteLine("=== Итоговые результаты ===");
        Team winner = teams[0];
        foreach (Team team in teams)
        {
            Console.WriteLine(team.Country + ": " + team.Points + " очков");
            if (team.Points > winner.Points)
            {
                winner = team;
            }
        }
        Console.WriteLine();
        Console.WriteLine("Победитель: " + winner.Country);
    }
}

class Program
{
    static void Main()
    {
        Team russia = new Team("Россия", 15);
        Team france = new Team("Франция", 15);
        Team china = new Team("Китай", 15);
        Team kazakhstan = new Team("Казахстан", 15);

        List<Team> teams = new List<Team>();
        teams.Add(russia);
        teams.Add(france);
        teams.Add(china);
        teams.Add(kazakhstan);

        List<IGame> games = new List<IGame>();
        games.Add(new Beach());
        games.Add(new Mousetrap());
        games.Add(new Sea());
        games.Add(new Fishing());
        games.Add(new Postmen());
        games.Add(new Hill());
        games.Add(new MyGame());

        BigRaces show = new BigRaces(teams, games);
        show.Start();
    }
}