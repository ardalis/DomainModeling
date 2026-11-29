namespace DomainModeling.Web.Tests.Infrastructure;

// Mirrors the JSON shape every sample's endpoints return.
public sealed record ProjectResponse(int Id, string Name, List<ToDoItemResponse> ToDoItems);

public sealed record ToDoItemResponse(int Id, string Name, string Description, bool IsDone);
