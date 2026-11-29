namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

/// <summary>
/// Publishes domain events after their changes have been saved.
/// </summary>
public interface IDomainEventDispatcher
{
  ValueTask DispatchAsync(DomainEventBase domainEvent, CancellationToken cancellationToken = default);
}
