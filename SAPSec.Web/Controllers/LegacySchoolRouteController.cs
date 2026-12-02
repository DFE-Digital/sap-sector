using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAPSec.Core.Features.SchoolDetails;
using SAPSec.Web.Services;

namespace SAPSec.Web.Controllers;

/// <summary>
/// Controller for redirecting users that have bookmarked legacy route design /school/{urn}.
/// Single Responsibility: HTTP handling and view selection only.
/// </summary>
[Route("school/{urn}")]
[Authorize]
public class LegacySchoolRouteController(IRequestSchoolAccessor requestSchoolAccessor) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string urn)
    {
        //check what phase the urn is
        var schoolDetails = await requestSchoolAccessor.GetAsync(HttpContext, urn);

        if (schoolDetails.IsAllThroughSchool())
            return RedirectToAction("Index", "School", new { area = "AllThrough", urn });

        if (schoolDetails.IsPrimarySchool())
            return RedirectToAction("Index", "School", new { area = "Primary", urn });

        if (schoolDetails.IsSecondarySchool())
            return RedirectToAction("Index", "School", new { area = "Secondary", urn });

        return NotFound();
    }
}