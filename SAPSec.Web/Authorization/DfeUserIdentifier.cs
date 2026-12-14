using Microsoft.Extensions.Options;
using SAPSec.Core.Authentication;
using Serilog.Core;
using System.Security.Claims;

namespace SAPSec.Web.Authorization;

/// <summary>
/// Determines if the current user is a DfE user based on their organisation name.
/// Users must have the text 'Department for Education' in their organisation name.
/// </summary>
public class DfeUserIdentifier(
    IUserService userService,
    IOptions<DfeUserOptions> options) : IDfeUserIdentifier
{
    public async Task<bool> IsDfeUserAsync(ClaimsPrincipal principal)
    {
        if (!userService.IsAuthenticated(principal))
        {
            return false;
        }

        var organisation = await userService.GetCurrentOrganisationAsync(principal);

        var isDfeUser = organisation?.Name?.Contains(options.Value.OrganisationName, StringComparison.OrdinalIgnoreCase) == true;

        return isDfeUser;
    }
}