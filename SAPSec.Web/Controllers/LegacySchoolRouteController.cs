using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAPSec.Core.Exceptions;
using SAPSec.Core.Features.SchoolDetails;
using SAPSec.Web.Authorization;
using SAPSec.Web.Services;

namespace SAPSec.Web.Controllers;

/// <summary>
/// Controller for redirecting users that have bookmarked legacy route design /school/{urn}/{segment}.
/// Only specific segments are matched as not all the current segments existed when users bookmarked pages.
/// </summary>
[Route("school/{urn:regex(^[[0-9]]{{6}}$)}/{segment:regex(^(" + "ks4-core-subjects|" +
                                                                "view-similar-schools|" +
                                                                "ks4-headline-measures|" +
                                                                "attendance|" +
                                                                "what-is-a-similar-school|" +
                                                                "school-details" +
                                                                ")$)?}")]
[Authorize(Policy = AuthorizationPolicies.SchoolAccess)]
public class LegacySchoolRouteController(IRequestSchoolAccessor requestSchoolAccessor) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string urn, string? segment)
    {
        SchoolDetails schoolDetails;

        try
        {
            schoolDetails = await requestSchoolAccessor.GetAsync(HttpContext, urn);
        }
        catch (NotFoundException)
        {
            return NotFound();
        }

        var segmentPath = segment is null ? string.Empty : $"/{Uri.EscapeDataString(segment)}";

        if (schoolDetails.IsAllThroughSchool())
            return LocalRedirect($"/school/all-through/{urn}{segmentPath}");

        if (schoolDetails.IsPrimarySchool())
            return LocalRedirect($"/school/primary/{urn}{segmentPath}");

        if (schoolDetails.IsSecondarySchool())
            return LocalRedirect($"/school/secondary/{urn}{segmentPath}");

        return NotFound();
    }
}
