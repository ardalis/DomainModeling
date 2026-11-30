using Ardalis.GuardClauses;
using Mediator;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

/// <summary>
/// Represents a single task in a project
/// </summary>
public class ToDoItem : EntityBase
{
  public ToDoItem(string name)
  {
    Name = Guard.Against.NullOrEmpty(name, nameof(name));
  }

  public string Name { get; set; } = "";
  public string Description { get; private set; } = "";
  public bool IsDone { get; private set; }

  public void MarkComplete()
  {
    if (IsDone) return;

    IsDone = true;
    RegisterDomainEvent(new ToDoItemCompletedEvent(this));
  }

  /// <summary>
  /// Handlers within domain entity classes can access private state of entities
  /// </summary>
  public class CompletedItemHandler : INotificationHandler<ToDoItemCompletedEvent>
  {
    public CompletedItemHandler() // TODO: Inject INotificationService here
    {
    }
    public ValueTask Handle(ToDoItemCompletedEvent domainEvent, CancellationToken cancellationToken)
    {
      NotificationService.NotifyToDoItemCompleted(domainEvent.ToDoItem);

      return ValueTask.CompletedTask;
    }
  }
}

// ToDoItem Events
public record ToDoItemCompletedEvent(ToDoItem ToDoItem) : DomainEventBase;
