﻿namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

/// <summary>
/// The aggregate root: the only way to change a project or its to-do items.
/// </summary>
// Sealed so a subclass can't override behavior and get around the invariants below
// (checked by the architecture tests; see the Bonus rule).
public sealed class Project : EntityBase, IAggregateRoot
{
  // Rule 5 (Encapsulated collections): the mutable list is private. Callers get a read-only view,
  // so the only way to add an item is AddItem, which enforces the aggregate's rules.
  private readonly List<ToDoItem> _toDoItems = [];

  // Rule 3 (Always-valid construction): this parameterless constructor exists only so EF Core
  // can rehydrate a saved project. It is private, so application code can't create an empty project.
  private Project() { }

  // Rule 3 (Always-valid construction): a project can't exist without a valid name.
  private Project(ProjectName name)
  {
    Name = name;
  }

  /// <summary>
  /// Starts a brand new project.
  /// </summary>
  // Rule 4 (Factory methods): creating a new project (a domain event in the life of the business)
  // is a separate path from EF Core loading an existing one through the private constructor.
  // Anything that should happen only on true creation, such as raising a ProjectCreated event, goes here.
  public static Project Create(ProjectName name) => new(name);

  // Rule 1 (Private setters) + Rule 8 (Strongly-typed IDs): only EF Core assigns the identity.
  public ProjectId Id { get; private set; } = ProjectId.Unassigned;

  // Rule 1 (Private setters) + Rule 9 (Value objects over primitives).
  public ProjectName Name { get; private set; }

  // Rule 5 (Encapsulated collections): exposed as IReadOnlyCollection, not List<T>.
  public IReadOnlyCollection<ToDoItem> ToDoItems => _toDoItems.AsReadOnly();

  /// <summary>
  /// Adds a new to-do item to this project.
  /// </summary>
  // Rule 6 (The aggregate root guards its children): a ToDoItem can only be created through its project,
  // so it always belongs to one and always passes the project's rules.
  public ToDoItem AddItem(ToDoItemName name)
  {
    EnsureNameIsUnique(name, itemBeingRenamed: null);

    var item = new ToDoItem(name);
    _toDoItems.Add(item);
    return item;
  }

  // Rule 2 (Intention-revealing behavior methods): "rename this item" instead of item.Name = ...
  // Rule 6 (The aggregate root guards its children): the change goes through the root, not the child.
  public void RenameItem(ToDoItemId itemId, ToDoItemName newName)
  {
    var item = GetItem(itemId);
    EnsureNameIsUnique(newName, itemBeingRenamed: item);
    item.Rename(newName);
  }

  // Rule 2 (Intention-revealing behavior methods) + Rule 6 (The aggregate root guards its children).
  public void CompleteItem(ToDoItemId itemId) => GetItem(itemId).MarkComplete();

  // Rule 2 (Intention-revealing behavior methods): the endpoint used to loop over the items itself.
  // Now the project knows what "complete everything" means.
  public void CompleteAllItems()
  {
    foreach (var item in _toDoItems)
    {
      item.MarkComplete();
    }
  }

  // Rule 7 (Aggregate-wide invariants live in the root): "no two items in a project share a name"
  // can't be checked by one ToDoItem or by ToDoItemName, because only the project sees all the items.
  private void EnsureNameIsUnique(ToDoItemName name, ToDoItem? itemBeingRenamed)
  {
    if (_toDoItems.Any(item => item != itemBeingRenamed && item.Name.IsSameNameAs(name)))
    {
      throw new DuplicateToDoItemNameException(name);
    }
  }

  private ToDoItem GetItem(ToDoItemId itemId) =>
    _toDoItems.FirstOrDefault(item => item.Id == itemId)
      ?? throw new InvalidOperationException($"Project {Id} has no to-do item {itemId}.");
}

/// <summary>
/// Thrown when a change would give two to-do items in the same project the same name.
/// </summary>
// Rule 7 (Aggregate-wide invariants live in the root): the invariant has its own exception type,
// so callers can turn it into a meaningful response (the endpoint returns 409 Conflict).
public sealed class DuplicateToDoItemNameException(ToDoItemName name)
  : Exception($"This project already has a to-do item named '{name}'.");
