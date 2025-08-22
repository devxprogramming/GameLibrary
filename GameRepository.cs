using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Dapper;
using System.Security.Cryptography.X509Certificates;

namespace GameLibraryManagement
{
    public class GameRepository
    {
        public readonly string _connectionString;

        public GameRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IEnumerable<Game> GetAllGames()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                //string sqlQuery = "";
                return connection.Query<Game>("SELECT * FROM Games");
            }
        }

        public Game? GetGameById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Games WHERE Id = @Id";
                return connection.QueryFirstOrDefault<Game>(sql, new { Id = id });
            }

        }

        public int AddGame(Game game)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Games (Title, Genre, Price, ReleaseDate) 
                           VALUES (@Title, @Genre, @Price, @ReleaseDate);";
                return connection.Execute(sql, game);
                
            }
        }

        // Update a game
        public int UpdateGameById(Game game)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Games 
                           SET Title = @Title, Genre = @Genre, Price = @Price, ReleaseDate = @ReleaseDate 
                           WHERE Id = @Id";
                return connection.Execute(sql, game);
            }
        }

        // Delete game base on Id
        public int DeleteGame(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "DELETE FROM Games WHERE Id = @Id";
                return connection.Execute(sql, new {Id = id} );
            }
        }
    }
}
