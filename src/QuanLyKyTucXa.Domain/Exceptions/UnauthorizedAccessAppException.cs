namespace QuanLyKyTucXa.Domain.Exceptions;

public class UnauthorizedAccessAppException : DomainException
{
    public UnauthorizedAccessAppException(string message = "Bạn không có quyền thực hiện chức năng này.")
        : base("UNAUTHORIZED", message)
    {
    }
}
