using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class Project_CompleteAllItems
{
  [Fact]
  public void MarksEveryItemDone_WhenItemsAreOpen()
  {
    // Arrange
    var project = Project.Create(ProjectName.From("Test Project"));
    project.AddItem(ToDoItemName.From("Write tests"));
    project.AddItem(ToDoItemName.From("Write code"));

    // Act
    project.CompleteAllItems();

    // Assert
    project.ToDoItems.ShouldAllBe(item => item.IsDone);
  }
}
