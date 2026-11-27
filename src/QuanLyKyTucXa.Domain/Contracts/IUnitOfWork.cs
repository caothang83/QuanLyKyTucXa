namespace QuanLyKyTucXa.Domain.Contracts;

public interface IUnitOfWork : IDisposable
{
    bool IsInTransaction { get; }
    void BeginTransaction();
    void Commit();
    void Rollback();
}
