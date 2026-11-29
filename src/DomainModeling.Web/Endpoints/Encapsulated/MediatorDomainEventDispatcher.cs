using Mediator;

namespace DomainModeling.Web.Endpoints.Encapsulated;

public class MediatorDomainEventDispatcher(IMediator mediator) : IDomainEventDispatcher
{
  public ValueTask DispatchAsync(DomainEventBase domainEvent, CancellationToken cancellationToken = default) =>
    mediator.Publish(domainEvent, cancellationToken);
}
