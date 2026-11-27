using Microsoft.Data.SqlClient;

namespace QuanLyKyTucXa.DAL.Database;

/// <summary>
/// Factory tạo kết nối SQL Server từ chuỗi cấu hình tập trung (appsettings.json).
/// </summary>
public class DbConnectionFactory
{
    public string ConnectionString { get; }

    public DbConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Chuỗi kết nối CSDL không được để trống.", nameof(connectionString));

        ConnectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(ConnectionString);
    }

    public SqlConnection CreateOpenConnection()
    {
        var connection = CreateConnection();
        connection.Open();
        return connection;
    }
}
