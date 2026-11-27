namespace QuanLyKyTucXa.Domain.Events;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}
