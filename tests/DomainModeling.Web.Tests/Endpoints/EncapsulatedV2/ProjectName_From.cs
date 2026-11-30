using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Shouldly;
using Vogen;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class ProjectName_From
{
  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  public void Throws_WhenNameIsBlank(string name)
  {
    Should.Throw<ValueObjectValidationException>(() => ProjectName.From(name));
  }

  [Fact]
  public void Throws_WhenNameIsLongerThanMaxLength()
  {
    Should.Throw<ValueObjectValidationException>(() => ProjectName.From(new string('x', ProjectName.MaxLength + 1)));
  }
}
