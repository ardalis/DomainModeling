using Mediator;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

public class MediatorDomainEventDispatcher(IMediator mediator) : IDomainEventDispatcher
{
  public ValueTask DispatchAsync(DomainEventBase domainEvent, CancellationToken cancellationToken = default) =>
    mediator.Publish(domainEvent, cancellationToken);
}
