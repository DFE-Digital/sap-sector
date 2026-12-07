//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Options;
//using SAPSec.Core.Authentication;
//using SAPSec.Core.FeatureFlags;
//using SAPSec.Web.Constants;
//using SAPSec.Web.Services;
//using SAPSec.Web.ViewModels;
//using SmartBreadcrumbs.Attributes;

//namespace SAPSec.Web.Controllers;

//[AllowAnonymous]
//public class HomeController(
//    IOptions<DfeSignInSettings> configuration,
//    IWebHostEnvironment environment,
//    IFeatureFlagService featureFlagService,
//    IStartPageService startPageService) : Controller
//{
//    [DefaultBreadcrumb(PageTitles.ServiceHome)]
//    public async Task<IActionResult> Index()
//    {
//        var startNowUrl = environment.IsProduction() ? configuration.Value.SignInUri : await startPageService.GetStartUrlAsync();
//        var enablePrimarySchools = await featureFlagService.IsEnabledAsync(Flags.EnablePrimarySchools);

//        return View(new HomeViewModel
//        {
//            StartNowUri = startNowUrl,
//            EnablePrimarySchools = enablePrimarySchools
//        });
//    }
//}
