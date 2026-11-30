using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class Project_AddItem
{
  [Fact]
  public void AddsOpenItem_WhenNameIsUnique()
  {
    // Arrange
    var project = Project.Create(ProjectName.From("Test Project"));

    // Act
    var item = project.AddItem(ToDoItemName.From("Write tests"));

    // Assert
    project.ToDoItems.ShouldHaveSingleItem().ShouldBeSameAs(item);
  }

  [Fact]
  public void ThrowsDuplicateName_WhenAnotherItemHasSameNameIgnoringCase()
  {
    // Arrange
    var project = Project.Create(ProjectName.From("Test Project"));
    project.AddItem(ToDoItemName.From("Write tests"));

    // Act / Assert
    Should.Throw<DuplicateToDoItemNameException>(() => project.AddItem(ToDoItemName.From("WRITE TESTS")));
  }
}
