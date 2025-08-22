using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Dapper;

public class GameRepository
{
    private readonly string _connectionString;

    // Constructor to initialize the connection string
    public GameRepository(string connection)
    {
        _connectionString = connection;
    }

    public IEnumerable<Game> GetAllGames()
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            connection.Open();
            string sql = "SELECT * FROM Games;";
            return connection.Query<Game>(sql);
        }
    }

    public void AddGame(Game game)
    {
        using (var connection = new SqlConnnection(_connectionString))
        {
            connection.Open();
            string sql = "INSERT INTO Games (Title, Genre, ReleaseDate, Platform, Developer, Publisher, Description) " +
                         "VALUES (@Title, @Genre, @ReleaseDate, @Platform, @Developer, @Publisher, @Description);";
            connection.Execute(sql, game);
        }
    }
}