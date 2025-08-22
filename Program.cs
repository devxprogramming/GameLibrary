using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Dapper;
// For configuration management and reading from appsettings.json
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using Azure.Core;

namespace GameLibraryManagement;

public class Program
{
    private static string connectionString;


    public static void Main(string[] args)
    {

        // Load appsettings.json
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        connectionString = config.GetConnectionString("GameLibraryDB");

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Game Library Management");
            Console.WriteLine("1. View all games");
            Console.WriteLine("2. Add a new game");
            Console.WriteLine("3. Update a game");
            Console.WriteLine("4. Delete a game");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            var repo = new GameRepository(connectionString);

            switch (choice)
            {
                case "1":
                    foreach (var g in repo.GetAllGames())
                        Console.WriteLine($"{g.Id}: {g.Title} - {g.Genre} - {g.Price:C} - {g.ReleaseDate:d}");
                    Console.ReadLine();
                    break;
                case "2":
                    var newGame = new Game
                    {
                        Title = Prompt("Enter title: "),
                        Genre = Prompt("Enter genre: "),
                        Price = decimal.Parse(Prompt("Enter price: ")),
                        ReleaseDate = DateTime.Parse(Prompt("Enter release date (yyyy-mm-dd): "))
                    };
                    repo.AddGame(newGame);
                    Console.WriteLine($"{newGame.Title} has been created successfully");
                    Console.ReadLine();
                    break;
                case "3":
                    Console.Write("Enter ID of the item you want to Update: ");
                    int itemId = int.Parse(Console.ReadLine());

                    // fetch the game if id is correct
                    var getGame = repo.GetGameById(itemId);
                    
                    if (getGame != null)
                    {
                        Console.WriteLine($"Is this game you want to update? \n {getGame.Title}");
                        var updateGame = new Game()
                        {
                            Id = itemId,
                            Title = Prompt("Enter new title: "),
                            Genre = Prompt("Enter new Genre: "),
                            Price = decimal.Parse(Prompt("Enter new price: ")),
                            ReleaseDate = DateTime.Parse(Prompt("Enter new release date: "))
                        };

                        repo.UpdateGameById(updateGame);
                        Console.WriteLine($"Game with ID {updateGame.Id} has been updated successfully.");
                        Console.ReadLine();
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"Game not found");
                        Console.ReadLine();
                        break ;
                    }


                case "4":
                    int gameId = int.Parse(Prompt("Enter the ID of the game you want to delete: "));
                    repo.DeleteGame(gameId);
                    Console.WriteLine($"Game deleted");
                    Console.ReadLine();
                    break;

                case "5":
                            return;
                        default:
                            Console.WriteLine("Invalid option. Press Enter to continue...");
                            Console.ReadLine();
                            break;
                        }
        }
    }
    private static string Prompt(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }
}

