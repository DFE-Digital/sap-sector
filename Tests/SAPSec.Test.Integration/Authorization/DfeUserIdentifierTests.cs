using FluentAssertions;
using Microsoft.Extensions.Options;
using SAPSec.Core.Authentication;
using SAPSec.Test.Common.Authentication;
using SAPSec.Web.Authorization;
using System.Security.Claims;

namespace SAPSec.Test.Integration.Authorization;

public class DfeUserIdentifierTests
{
    private const string ConfiguredOrganisationName = "Department for Education";

    [Theory]
    [InlineData("Department for Education")]
    [InlineData("department for education")]
    [InlineData("DEPARTMENT FOR EDUCATION")]
    [InlineData("The Department for Education")]
    public async Task UserWithDfeOrganisationName_IsDfeUser(string organisationName)
    {
        (await IsDfeUserAsync(organisationName, ConfiguredOrganisationName)).Should().BeTrue();
    }

    [Theory]
    [InlineData("Wetherby High School")]
    [InlineData("Department of Education")]
    [InlineData("")]
    public async Task UserWithAnotherOrganisationName_IsNotDfeUser(string organisationName)
    {
        (await IsDfeUserAsync(organisationName, ConfiguredOrganisationName)).Should().BeFalse();
    }

    [Fact]
    public async Task UserWithDfeOrganisationName_SignedInAsASchool_IsStillDfeUser()
    {
        (await IsDfeUserAsync("Department for Education", ConfiguredOrganisationName, OrganisationCategoryIds.Establishment))
            .Should().BeTrue();
    }

    [Fact]
    public async Task UserWhoIsNotSignedIn_IsNotDfeUser()
    {
        var identifier = CreateIdentifier("Department for Education", ConfiguredOrganisationName);
        var principal = new ClaimsPrincipal(new ClaimsIdentity());

        (await identifier.IsDfeUserAsync(principal)).Should().BeFalse();
    }

    private static Task<bool> IsDfeUserAsync(
        string organisationName,
        string configuredOrganisationName,
        string categoryId = OrganisationCategoryIds.LocalAuthority) =>
        CreateIdentifier(organisationName, configuredOrganisationName, categoryId)
            .IsDfeUserAsync(new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "user-1")], "TestAuth")));

    private static DfeUserIdentifier CreateIdentifier(
        string organisationName,
        string configuredOrganisationName,
        string categoryId = OrganisationCategoryIds.LocalAuthority) =>
        new(
            new MockDsiUserService(new TestUserOrganisation { CategoryId = categoryId, Name = organisationName }),
            Options.Create(new DfeUserOptions { OrganisationName = configuredOrganisationName }));
}
