using SAPSec.Test.Integration.Setup;

namespace SAPSec.Test.Integration.Tests;

public class LegacySchoolRouteControllerTests(JsonRepositoryIntegrationTestFixture fixture)
{
    //[Theory]
    //[InlineData("/school/150338")] //primary
    //[InlineData("/school/149078")] //secondary
    //[InlineData("/school/149905")] //all-through
    //public async Task Legacy_Route_Redirects_To_Correct_Page(string url)
    //{
    //    var response = await fixture.Client.GetAsync(url);

    //    response.StatusCode.Should().Be(HttpStatusCode.OK);
    //    response.Content.Headers.ContentType?.MediaType.Should().Be("text/html");

    //    var content = await response.Content.ReadAsStringAsync();
    //    content.Should().Contain($"{PageTitles.ServiceHome} - {LayoutConstants.ServiceName} - GOV.UK");
    //}
}