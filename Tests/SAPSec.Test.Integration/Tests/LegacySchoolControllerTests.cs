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
    [InlineData("/school/100171/ks4-core-subjects", "/school/all-through/100171/ks4-core-subjects")]
    [InlineData("/school/100171/view-similar-schools", "/school/all-through/100171/view-similar-schools")]
    [InlineData("/school/100171/ks4-headline-measures", "/school/all-through/100171/ks4-headline-measures")]
    [InlineData("/school/100171/attendance", "/school/all-through/100171/attendance")]
    [InlineData("/school/100171/what-is-a-similar-school", "/school/all-through/100171/what-is-a-similar-school")]
    [InlineData("/school/100171/school-details", "/school/all-through/100171/school-details")]
    public async Task Legacy_Controller_Redirects_To_Correct_Page(string url, string redirect)
    {
        var response = await fixture.NonRedirectingClient.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.OriginalString.Should().Be(redirect);
    }

    [Theory]
    [InlineData("/school/10002")]
    [InlineData("/school/999999")]
    [InlineData("/school/105574/invalid-route")]
    public async Task Legacy_Controller_Does_Not_Match_Invalid_Urls(string url)
    {
        var response = await fixture.NonRedirectingClient.GetAsync(url);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Headers.Location.Should().BeNull();
    }
}