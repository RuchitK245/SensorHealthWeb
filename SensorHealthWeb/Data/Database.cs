using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using SensorHealthWeb.Models;

namespace SensorHealthWeb.Data
{
    public static class Database
    {
        private static string connectionString = "Data Source=sensorhealth.db";

        // ---------------------------------------------------------
        // Helper: Get SQLite connection
        // ---------------------------------------------------------
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }

        // ---------------------------------------------------------
        // LOGIN: Validate User (Username = Email)
        // ---------------------------------------------------------
        public static User? ValidateUser(string email, string password)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT Id, Username, Role
                           FROM Users
                           WHERE Username=@u AND Password=@p
                           LIMIT 1";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", email);
            cmd.Parameters.AddWithValue("@p", password);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Email = reader.GetString(1),  // Username is email
                    Role = reader.GetString(2)
                };
            }

            return null;
        }

        // ---------------------------------------------------------
        // REGISTER: Check if user already exists
        // ---------------------------------------------------------
        public static bool CheckUserExists(string email)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT COUNT(*) FROM Users WHERE Username=@u";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", email);

            long count = (long)cmd.ExecuteScalar();
            return count > 0;
        }

        // ---------------------------------------------------------
        // REGISTER: Create new user
        // ---------------------------------------------------------
        public static void CreateUser(string email, string password, string role)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = @"INSERT INTO Users (Username, Password, Role)
                           VALUES (@u, @p, @r)";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", email);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@r", role);

            cmd.ExecuteNonQuery();
        }

        // ---------------------------------------------------------
        // Get All Patients from Users table
        // ---------------------------------------------------------
        public static List<Patient> GetPatients()
        {
            var list = new List<Patient>();

            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT Id, Username FROM Users WHERE Role='Patient'";

            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                string email = reader.GetString(1);

                list.Add(new Patient
                {
                    Id = reader.GetInt32(0),
                    Name = email,
                    Email = email
                });
            }

            return list;
        }

        // ---------------------------------------------------------
        // Get ALL Sessions for a patient
        // ---------------------------------------------------------
        public static List<dynamic> GetSessions(int patientId)
        {
            var list = new List<dynamic>();

            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT Id, UploadedAt, PeakPressure, ContactArea, FrameCount
                           FROM Sessions 
                           WHERE UserId=@id
                           ORDER BY UploadedAt ASC";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", patientId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new
                {
                    Id = reader.GetInt32(0),
                    UploadedAt = reader.GetString(1),
                    PeakPressure = reader.GetInt32(2),
                    ContactArea = reader.GetDouble(3),
                    FrameCount = reader.GetInt32(4)
                });
            }

            return list;
        }

        // ---------------------------------------------------------
        // Get single session
        // ---------------------------------------------------------
        public static dynamic? GetSession(int sessionId)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT Id, UploadedAt, PeakPressure, ContactArea, FrameCount
                           FROM Sessions WHERE Id=@id LIMIT 1";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", sessionId);

            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                return new
                {
                    Id = reader.GetInt32(0),
                    UploadedAt = reader.GetString(1),
                    PeakPressure = reader.GetInt32(2),
                    ContactArea = reader.GetDouble(3),
                    FrameCount = reader.GetInt32(4)
                };
            }

            return null;
        }

        // ---------------------------------------------------------
        // Get clinician comment for a session
        // ---------------------------------------------------------
        public static dynamic? GetComment(int sessionId)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT CommentText 
                           FROM Comments 
                           WHERE SessionId=@id 
                           LIMIT 1";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", sessionId);

            object? result = cmd.ExecuteScalar();
            if (result == null)
                return null;

            return new { CommentText = result.ToString() };
        }

        // ---------------------------------------------------------
        // Heart rate data for graphs
        // ---------------------------------------------------------
        public static double[] GetHeartRateData(int patientId)
        {
            var data = new List<double>();

            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT HeartRate FROM Sessions WHERE UserId=@id";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", patientId);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                data.Add(reader.GetDouble(0));
            }

            return data.ToArray();
        }

        // ---------------------------------------------------------
        // FEEDBACK SYSTEM: Save patient feedback
        // ---------------------------------------------------------
        public static void SavePatientFeedback(string email, string comment)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = @"INSERT INTO PatientFeedback (UserEmail, CommentText, SubmittedAt)
                           VALUES (@email, @text, datetime('now'))";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@text", comment);

            cmd.ExecuteNonQuery();
        }

        // ---------------------------------------------------------
        // Get ALL patient feedback
        // ---------------------------------------------------------
        public static List<dynamic> GetAllPatientFeedback()
        {
            var list = new List<dynamic>();

            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT 
                                Id,
                                COALESCE(UserEmail, 'Unknown'),
                                COALESCE(CommentText, ''),
                                COALESCE(SubmittedAt, '')
                           FROM PatientFeedback
                           ORDER BY Id DESC";

            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new
                {
                    Id = reader.GetInt32(0),
                    Email = reader.GetString(1),
                    Comment = reader.GetString(2),
                    SubmittedAt = reader.GetString(3)
                });
            }

            return list;
        }

        // ---------------------------------------------------------
        // Get feedback for one patient by email
        // ---------------------------------------------------------
        public static List<dynamic> GetFeedbackByEmail(string email)
        {
            var list = new List<dynamic>();

            using var conn = GetConnection();
            conn.Open();

            string sql = @"SELECT CommentText, SubmittedAt
                           FROM PatientFeedback
                           WHERE UserEmail=@email
                           ORDER BY SubmittedAt DESC";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new
                {
                    Comment = reader.GetString(0),
                    SubmittedAt = reader.GetString(1)
                });
            }

            return list;
        }

        // ---------------------------------------------------------
        // ADMIN: Get all users
        // ---------------------------------------------------------
        public static List<dynamic> GetAllUsers()
        {
            var list = new List<dynamic>();

            using var conn = GetConnection();
            conn.Open();

            string sql = "SELECT Id, Username, Role FROM Users ORDER BY Id ASC";

            using var cmd = new SqliteCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new
                {
                    Id = reader.GetInt32(0),
                    Email = reader.GetString(1),
                    Role = reader.GetString(2)
                });
            }

            return list;
        }

        // ---------------------------------------------------------
        // ADMIN: Delete user
        // ---------------------------------------------------------
        public static void DeleteUser(int id)
        {
            using var conn = GetConnection();
            conn.Open();

            string sql = "DELETE FROM Users WHERE Id=@id";

            using var cmd = new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
