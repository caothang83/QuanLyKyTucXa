namespace QuanLyKyTucXa.Domain.Exceptions;

public class BusinessRuleException : DomainException
{
    public BusinessRuleException(string message, string errorCode = "BUSINESS_RULE_VIOLATION")
        : base(errorCode, message)
    {
    }
}
