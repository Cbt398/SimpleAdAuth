using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleAdAuth.Data
{
    public class UserRepository
    {

        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void AddUser(User user, string password)
        {
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Users (Name, Email, PasswordHash) VALUES" +
                "(@name, @email, @hash)";
            cmd.Parameters.AddWithValue("@name", user.Name);
            cmd.Parameters.AddWithValue("@email", user.Email);
            cmd.Parameters.AddWithValue("@hash", user.PasswordHash);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public void NewAd(Ad ad)
        {

            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "INSERT INTO Ad (Ad, Cell, UserId, Date) VALUES" +
                "(@text, @cell, @userId, @Date)";
            cmd.Parameters.AddWithValue("@text", ad.Text);
            cmd.Parameters.AddWithValue("@cell", ad.Cell);
            cmd.Parameters.AddWithValue("@userId", ad.UserId);
            cmd.Parameters.AddWithValue("@date", ad.Date);
            connection.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Ad> GetAllAds()
        {

            var ads = new List<Ad>();

            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"SELECT Ad.*, Users.Name AS UserName FROM Ad 
                                JOIN Users ON Ad.UserId = Users.Id";
            connection.Open();
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                ads.Add(new Ad
                {
                    Id = (int)reader["Id"],
                    UserId = (int)reader["UserId"],
                    Cell = (string)reader["Cell"],
                    Text = (string)reader["Ad"],
                    Date = (DateTime)reader["Date"],
                    UserName = (string)reader["UserName"],
                });
            }

            return ads;
        }

        public User Login(string email, string password)
        {
            var user = GetByEmail(email);
            if (user == null)
            {
                return null;
            }

            var hash = user.PasswordHash;
            if (!BCrypt.Net.BCrypt.Verify(password, hash))
            {
                return null;
            }

            return user;

        }

        public User GetByEmail(string email)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Users WHERE Email = @email";
            cmd.Parameters.AddWithValue("@email", email);
            connection.Open();
            var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                return null;
            }

            return new User
            {
                Id = (int)reader["Id"],
                Name = (string)reader["Name"],
                PasswordHash = (string)reader["PasswordHash"],
                Email = (string)reader["Email"]
            };
        }

        public List<Ad> GetAdsByUserId(int userId)
        {
            var ads = new List<Ad>();
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Ad WHERE UserId = @userId";
            cmd.Parameters.AddWithValue("@userId", userId);
            connection.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                ads.Add(new Ad
                {
                    Id = (int)reader["Id"],
                    UserId = (int)reader["UserId"],
                    Cell = (string)reader["Cell"],
                    Text = (string)reader["Ad"],
                    Date = (DateTime)reader["Date"],
                });
            }
            return ads;
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Ad WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            connection.Open();
            cmd.ExecuteNonQuery();
        }
    }
}

