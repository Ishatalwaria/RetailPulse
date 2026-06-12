using System.Data;
using Npgsql;

namespace RetailPulse.Data;

public class ReportRepository
{
    public DataTable ExecuteQuery(
        string sql,
        params NpgsqlParameter[] parameters)
    {
        using var conn =
            DbConnectionFactory.CreateConnection();

        conn.Open();

        using var cmd =
            new NpgsqlCommand(sql, conn);

        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);

        using var da =
            new NpgsqlDataAdapter(cmd);

        DataTable dt = new();

        da.Fill(dt);

        return dt;
    }
}