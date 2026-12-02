using FluentAssertions;
using SAPSec.Test.Integration.Setup;
using System.Net;

namespace SAPSec.Test.Integration.Tests;

[Collection("JsonRepositoryIntegrationTestsCollection")]
public class LegacySchoolRouteControllerTests(JsonRepositoryIntegrationTestFixture fixture)
{
    [Theory]
    [InlineData("/school/100025", "/school/primary/100025")] //primary
    [InlineData("/school/105574", "/school/secondary/105574")] //secondary
    [InlineData("/school/100171", "/school/all-through/100171")] //all-through
    [InlineData("/school/100171/view-similar-schools", "/school/all-through/100171/view-similar-schools")]
    [InlineData("/school/100171/attendance", "/school/all-through/100171/attendance")]
    public async Task Legacy_Route_Redirects_To_Correct_Page(string url, string redirect)
    {
        var response = await fixture.NonRedirectingClient.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.OriginalString.Should().Be(redirect);
    }
}