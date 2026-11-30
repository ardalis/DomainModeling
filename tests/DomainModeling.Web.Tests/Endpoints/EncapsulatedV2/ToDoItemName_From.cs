using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Shouldly;
using Vogen;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class ToDoItemName_From
{
  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  public void Throws_WhenNameIsBlank(string name)
  {
    Should.Throw<ValueObjectValidationException>(() => ToDoItemName.From(name));
  }

  [Fact]
  public void Throws_WhenNameIsLongerThanMaxLength()
  {
    Should.Throw<ValueObjectValidationException>(() => ToDoItemName.From(new string('x', ToDoItemName.MaxLength + 1)));
  }

  [Fact]
  public void TrimsWhitespace_WhenNameIsPadded()
  {
    ToDoItemName.From("  Write tests  ").Value.ShouldBe("Write tests");
  }
}
