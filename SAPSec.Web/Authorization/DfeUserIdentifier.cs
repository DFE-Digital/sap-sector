using Microsoft.Extensions.Options;
using SAPSec.Core.Authentication;
using Serilog.Core;
using System.Security.Claims;

namespace SAPSec.Web.Authorization;

/// <summary>
/// Recognises DfE staff by the domain of the email address they signed in with. This does not look at the
/// organisation they signed in as, so DfE staff count as DfE users even when signed in for a school.
/// </summary>
public class DfeUserIdentifier(
    IUserService userService,
    IOptions<DfeUserOptions> options,
    ILogger<DfeUserIdentifier> logger) : IDfeUserIdentifier
{
    public async Task<bool> IsDfeUserAsync(ClaimsPrincipal principal)
    {
        if (!userService.IsAuthenticated(principal))
        {
            return false;
        }

        var organisation = await userService.GetCurrentOrganisationAsync(principal);

        var isDfeUser = organisation?.Name?.Contains(options.Value.OrganisationName, StringComparison.OrdinalIgnoreCase) == true;

        logger.LogInformation(
          "DfE user check. OrganisationId: {OrganisationId}. Name: {OrganisationName}. IsDfeUser: {IsDfeUser}.",
          organisation?.Id,
          organisation?.Name,
          isDfeUser);

        return isDfeUser;
    }
}



//public class DfeUserIdentifier(IUserService userService, ILogger<DfeUserIdentifier> logger) : IDfeUserIdentifier
//{
//    public const string DfeNameText = "Department for Education";

//    public async Task<bool> IsDfeUserAsync(ClaimsPrincipal principal)
//    {
//        if (!userService.IsAuthenticated(principal))
//        {
//            return false;
//        }

//        var organisation = await userService.GetCurrentOrganisationAsync(principal);

//        var isDfeUser = organisation?.Name?.Contains(DfeNameText, StringComparison.OrdinalIgnoreCase) == true;

//        logger.LogInformation(
//            "DfE user check. OrganisationId: {OrganisationId}. Name: {OrganisationName}. IsDfeUser: {IsDfeUser}.",
//            organisation?.Id,
//            organisation?.Name,
//            isDfeUser);

//        return isDfeUser;
//    }
//}