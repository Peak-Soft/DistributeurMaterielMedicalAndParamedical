using DentalManager.Domain.Entities;
using MediatR;

namespace DentalManager.Infrastructure.Events;

public interface IDomainEventDispatcher
{
    Task DispatchAndClearEventsAsync(IEnumerable<BaseEntity> entities, CancellationToken ct = default);
}

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IMediator _mediator;

    public DomainEventDispatcher(IMediator mediator) => _mediator = mediator;

    public async Task DispatchAndClearEventsAsync(IEnumerable<BaseEntity> entities, CancellationToken ct = default)
    {
        foreach (var entity in entities)
        {
            var events = entity.DomainEvents.ToList();
            entity.ClearDomainEvents();

            foreach (var domainEvent in events)
            {
                await _mediator.Publish(domainEvent, ct);
            }
        }
    }
}
