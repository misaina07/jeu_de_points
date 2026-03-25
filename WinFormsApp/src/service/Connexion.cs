using Npgsql;

namespace WinFormsApp.src.service;

public static class Connexion
{
    private static string ConnectionString
    {
        get
        {
            var host = Environment.GetEnvironmentVariable("PGHOST") ?? "localhost";
            var port = Environment.GetEnvironmentVariable("PGPORT") ?? "5432";
            var username = Environment.GetEnvironmentVariable("PGUSER") ?? "postgres";
            var password = Environment.GetEnvironmentVariable("PGPASSWORD") ?? "qazx";
            var database = Environment.GetEnvironmentVariable("PGDATABASE") ?? "JeuPointDB";

            return $"Host={host};Port={port};Username={username};Password={password};Database={database}";
        }
    }

    public static NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(ConnectionString);
    }

    public static bool IsAvailable()
    {
        try
        {
            using var connection = CreateConnection();
            connection.Open();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
