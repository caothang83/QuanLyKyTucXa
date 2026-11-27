using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyKyTucXa.Domain.Contracts;

namespace QuanLyKyTucXa.DAL.Database;

/// <summary>
/// Quản lý kết nối và giao dịch ACID (Begin / Commit / Rollback) dùng chung cho các Repository.
/// </summary>
public sealed class SqlUnitOfWork : IUnitOfWork
{
    private readonly DbConnectionFactory _connectionFactory;
    private SqlConnection? _connection;
    private SqlTransaction? _transaction;
    private bool _disposed;

    public SqlUnitOfWork(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
    }

    public bool IsInTransaction => _transaction is not null;

    public SqlConnection Connection
    {
        get
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_connection is null)
            {
                _connection = _connectionFactory.CreateOpenConnection();
            }
            else if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }
    }

    public SqlTransaction? Transaction => _transaction;

    public SqlCommand CreateCommand(string commandText)
    {
        var command = Connection.CreateCommand();
        command.CommandText = commandText;
        command.CommandType = CommandType.Text;
        if (_transaction is not null)
        {
            command.Transaction = _transaction;
        }
        return command;
    }

    public void BeginTransaction()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_transaction is not null)
            throw new InvalidOperationException("Giao dịch đã được khởi tạo trước đó.");

        _transaction = Connection.BeginTransaction();
    }

    public void Commit()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_transaction is null)
            throw new InvalidOperationException("Không có giao dịch nào đang mở để Commit.");

        try
        {
            _transaction.Commit();
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Rollback()
    {
        if (_disposed || _transaction is null)
            return;

        try
        {
            _transaction.Rollback();
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        if (_transaction is not null)
        {
            try
            {
                _transaction.Rollback();
            }
            catch
            {
                // Bỏ qua lỗi rollback khi đang dọn dẹp kết nối đã đóng
            }
            finally
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }

        if (_connection is not null)
        {
            _connection.Dispose();
            _connection = null;
        }

        _disposed = true;
    }
}
