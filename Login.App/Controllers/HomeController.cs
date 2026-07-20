using Login.Domain.ApiClients;
using Login.Domain.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Login.App.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAuthApiClient _authApiClient;

        public HomeController(IAuthApiClient authApiClient)
        {
            _authApiClient = authApiClient;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var jwt = HttpContext.Session.GetString("JwtToken");
            var key = HttpContext.Session.GetString("DynamicKey");

            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(key))
                return RedirectToAction("Login", "Account");

            try
            {
                var profile = await _authApiClient.GetProfileAsync<UserProfileResponse>(jwt, key);
                return View(profile);
            }
            catch
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }
    }
}