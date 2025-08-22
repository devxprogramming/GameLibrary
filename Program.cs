using System;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.ComponentModel;
// For configuration management and reading from appsettings.json
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Diagnostics;
using System.Xml;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using Microsoft.IdentityModel.Tokens;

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

            var repo = new GameLibraryManagement.

            switch (choice)
            {
                case "1":
                    ViewGames();
                    break;
                case "2":
                    AddGame();
                    break;  //case "3":
                //    UpdateGame();
                //    break;
                //case "4":
                //    DeleteGame();
                //    break;
              
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option. Press Enter to continue...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}

