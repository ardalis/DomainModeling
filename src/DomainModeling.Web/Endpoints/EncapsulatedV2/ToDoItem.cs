using Mediator;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

/// <summary>
/// Represents a single task in a project
/// </summary>
// Sealed so a subclass can't override behavior and get around the item's rules
// (checked by the architecture tests; see the Bonus rule).
public sealed class ToDoItem : EntityBase
{
  // Rule 3 (Always-valid construction): for EF Core rehydration only.
  private ToDoItem() { }

  // Rule 3 (Always-valid construction): an item always has a valid name.
  // Rule 6 (The aggregate root guards its children): internal, so only Project.AddItem creates items.
  // Rule 9 (Value objects over primitives): no guard clause here any more. ToDoItemName did the checking.
  internal ToDoItem(ToDoItemName name)
  {
    Name = name;
  }

  // Rule 1 (Private setters) + Rule 8 (Strongly-typed IDs).
  public ToDoItemId Id { get; private set; } = ToDoItemId.Unassigned;

  // Rule 1 (Private setters): the public setter is gone. Renaming goes through Project.RenameItem.
  public ToDoItemName Name { get; private set; }

  // Rule 1 (Private setters).
  public string Description { get; private set; } = "";

  // Rule 1 (Private setters): IsDone only changes through MarkComplete.
  public bool IsDone { get; private set; }

  // Rule 6 (The aggregate root guards its children): internal, so only Project can call it,
  // after checking that the new name is unique within the project (Rule 7).
  internal void Rename(ToDoItemName newName) => Name = newName;

  // Rule 2 (Intention-revealing behavior methods): "mark complete" instead of IsDone = true.
  // Rule 6 (The aggregate root guards its children): internal, so callers use Project.CompleteItem.
  internal void MarkComplete()
  {
    if (IsDone) return;

    IsDone = true;
    // Rule 10 (Domain events): the side effect (notifying people) is announced here and handled
    // elsewhere, so the entity stays focused on its own state.
    RegisterDomainEvent(new ToDoItemCompletedEvent(this));
  }

  /// <summary>
  /// Handlers within domain entity classes can access private state of entities
  /// </summary>
  // Rule 10 (Domain events): reacts to the event after the change is saved.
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
// Rule 10 (Domain events).
public record ToDoItemCompletedEvent(ToDoItem ToDoItem) : DomainEventBase;
