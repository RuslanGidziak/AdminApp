using NUnit.Framework;

namespace AdminApp.Tests;

[TestFixture]
public class MappingTests
{
    [Test]
    public void AutoMapperConfiguration_IsValid()
    {
        TestHelpers.CreateMapper().ConfigurationProvider.AssertConfigurationIsValid();
    }
}
