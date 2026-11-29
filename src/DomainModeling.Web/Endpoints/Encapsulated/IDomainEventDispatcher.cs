namespace DomainModeling.Web.Endpoints.Encapsulated;

/// <summary>
/// Publishes domain events after their changes have been saved.
/// </summary>
public interface IDomainEventDispatcher
{
  ValueTask DispatchAsync(DomainEventBase domainEvent, CancellationToken cancellationToken = default);
}
