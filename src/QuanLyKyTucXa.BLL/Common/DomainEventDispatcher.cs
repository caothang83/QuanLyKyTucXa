using Microsoft.Extensions.DependencyInjection;
using QuanLyKyTucXa.Domain.Events;

namespace QuanLyKyTucXa.BLL.Common;

/// <summary>
/// Bộ điều phối sự kiện miền (Observer Pattern) gửi sự kiện tới toàn bộ Handler đã đăng ký trong DI.
/// </summary>
public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public DomainEventDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public void Dispatch<TEvent>(TEvent domainEvent) where TEvent : IDomainEvent
    {
        ArgumentNullException.ThrowIfNull(domainEvent);

        var handlers = _serviceProvider.GetServices<IDomainEventHandler<TEvent>>();
        foreach (var handler in handlers)
        {
            handler.Handle(domainEvent);
        }
    }
}
