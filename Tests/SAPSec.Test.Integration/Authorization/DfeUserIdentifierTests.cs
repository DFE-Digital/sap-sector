using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using SAPSec.Core.Authentication;
using SAPSec.Test.Common.Authentication;
using SAPSec.Web.Authorization;
using System.Security.Claims;

namespace SAPSec.Test.Integration.Authorization;

public class DfeUserIdentifierTests
{
    [Theory]
    [InlineData("Department for Education")]
    [InlineData("DEPARTMENT FOR EDUCATION")]
    [InlineData("The Department for Education (DfE)")]
    [InlineData("Some Prefix - department for education - Some Suffix")]
    public async Task OrganisationWithDfeName_IsDfeUser(string name)
    {
        (await IsDfeUserAsync(name)).Should().BeTrue();
    }

    [Fact]
    public async Task DfeName_WhenSignedInAsAnyCategory_IsStillDfeUser()
    {
        (await IsDfeUserAsync("Department for Education", OrganisationCategoryIds.Establishment)).Should().BeTrue();
    }

    [Theory]
    [InlineData("TEST ORGANISATION LTD")]
    [InlineData("Department of Health")]
    [InlineData("")]
    public async Task OrganisationWithoutDfeName_IsNotDfeUser(string name)
    {
        (await IsDfeUserAsync(name)).Should().BeFalse();
    }

    [Fact]
    public async Task UserWhoIsNotSignedIn_IsNotDfeUser()
    {
        var identifier = new DfeUserIdentifier(new StubUserService("Department for Education"), NullLogger<DfeUserIdentifier>.Instance);

        (await identifier.IsDfeUserAsync(new ClaimsPrincipal(new ClaimsIdentity()))).Should().BeFalse();
    }

    private static Task<bool> IsDfeUserAsync(
        string name,
        string categoryId = OrganisationCategoryIds.LocalAuthority) =>
        new DfeUserIdentifier(new StubUserService(name, categoryId), NullLogger<DfeUserIdentifier>.Instance)
            .IsDfeUserAsync(new ClaimsPrincipal(new ClaimsIdentity([new Claim("sub", "user-1")], "TestAuth")));

    private sealed class StubUserService(string name, string categoryId = OrganisationCategoryIds.LocalAuthority) : IUserService
    {
        public Task<User?> GetUserFromClaimsAsync(ClaimsPrincipal principal) => Task.FromResult<User?>(null);

        public Task<Organisation?> GetCurrentOrganisationAsync(ClaimsPrincipal principal) =>
            Task.FromResult<Organisation?>(new Organisation
            {
                Id = "org-1",
                Name = name,
                Category = new Category { Id = categoryId }
            });

        public Task<bool> SetCurrentOrganisationAsync(ClaimsPrincipal principal, string organisationId) => Task.FromResult(false);

        public string? GetUserId(ClaimsPrincipal principal) => null;

        public string? GetUserEmail(ClaimsPrincipal principal) => null;

        public bool IsAuthenticated(ClaimsPrincipal principal) => principal.Identity?.IsAuthenticated == true;

        public bool HasRole(ClaimsPrincipal principal, string role) => false;
    }
}
