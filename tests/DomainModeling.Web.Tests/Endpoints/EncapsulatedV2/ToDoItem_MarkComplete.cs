using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class ToDoItem_MarkComplete
{
  [Fact]
  public void RegistersCompletedEvent_WhenItemIsNotDone()
  {
    // Arrange
    var item = ProjectFixtures.Make().AddItem(ToDoItemName.From("Write tests"));

    // Act
    item.MarkComplete();

    // Assert
    item.Events.ShouldHaveSingleItem()
      .ShouldBeOfType<ToDoItemCompletedEvent>()
      .ToDoItem.ShouldBeSameAs(item);
  }

  [Fact]
  public void RegistersNoAdditionalEvent_WhenItemIsAlreadyDone()
  {
    // Arrange
    var item = ProjectFixtures.Make().AddItem(ToDoItemName.From("Write tests"));
    item.MarkComplete();
    item.ClearDomainEvents();

    // Act
    item.MarkComplete();

    // Assert
    item.Events.ShouldBeEmpty();
  }
}

file static class ProjectFixtures
{
  public static Project Make() => Project.Create(ProjectName.From("Test Project"));
}
