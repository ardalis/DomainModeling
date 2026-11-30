using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class ToDoItem_MarkComplete
{
  [Fact]
  public void RegistersCompletedEvent_WhenItemIsNotDone()
  {
    // Arrange
    var item = new ToDoItem("Write tests");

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
    var item = new ToDoItem("Write tests");
    item.MarkComplete();
    item.ClearDomainEvents();

    // Act
    item.MarkComplete();

    // Assert
    item.Events.ShouldBeEmpty();
  }
}
