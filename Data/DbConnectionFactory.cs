using System.Configuration;
using Npgsql;

namespace RetailPulse.Data;

public static class DbConnectionFactory
{
    public static NpgsqlConnection CreateConnection()
    {
        string connectionString =
            ConfigurationManager
            .ConnectionStrings["RetailPulseDb"]
            .ConnectionString;

        return new NpgsqlConnection(connectionString);
    }
}