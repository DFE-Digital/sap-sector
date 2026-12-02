using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAPSec.Core.Features.SchoolDetails;
using SAPSec.Web.Services;

namespace SAPSec.Web.Controllers;

/// <summary>
/// Controller for redirecting users that have bookmarked legacy route design /school/{urn}/{segment}.
/// Single Responsibility: HTTP handling and view selection only.
/// </summary>
[Route("school/{urn}/{segment?}")]
[Authorize]
public class LegacySchoolRouteController(IRequestSchoolAccessor requestSchoolAccessor) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string urn, string? segment)
    {
        var schoolDetails = await requestSchoolAccessor.GetAsync(HttpContext, urn);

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