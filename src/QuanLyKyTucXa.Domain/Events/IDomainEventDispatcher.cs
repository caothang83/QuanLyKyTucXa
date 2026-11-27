namespace QuanLyKyTucXa.Domain.Events;

public interface IDomainEventDispatcher
{
    void Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent;
}
