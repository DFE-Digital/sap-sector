using SAPSec.Core.Authentication;
using System.Security.Claims;

namespace SAPSec.Web.Authorization;

/// <summary>
/// Recognises DfE staff by the name of the DSI organisation they are signed in as. Anyone else is not
/// treated as internal and is authorised by their organisation category instead.
/// </summary>
public class DfeUserIdentifier(IUserService userService, ILogger<DfeUserIdentifier> logger) : IDfeUserIdentifier
{
    public const string DfeNameText = "Department for Education";

    public async Task<bool> IsDfeUserAsync(ClaimsPrincipal principal)
    {
        if (!userService.IsAuthenticated(principal))
        {
            return false;
        }

        var organisation = await userService.GetCurrentOrganisationAsync(principal);

        var isDfeUser = organisation?.Name?.Contains(DfeNameText, StringComparison.OrdinalIgnoreCase) == true;

        logger.LogInformation(
            "DfE user check. OrganisationId: {OrganisationId}. Name: {OrganisationName}. IsDfeUser: {IsDfeUser}.",
            organisation?.Id,
            organisation?.Name,
            isDfeUser);

        return isDfeUser;
    }
}
