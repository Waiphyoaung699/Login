using Login.Domain.ApiClients;
using Login.Domain.Models.Requests;
using Login.Domain.Models.Responses;
using Microsoft.AspNetCore.Mvc;

namespace Login.App.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthApiClient _authApiClient;

        public AccountController(IAuthApiClient authApiClient)
        {
            _authApiClient = authApiClient;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            try
            {
                var result = await _authApiClient.LoginAsync(request);

                HttpContext.Session.SetString("JwtToken", result.Token ?? string.Empty);
                HttpContext.Session.SetString("DynamicKey", result.EncryptionKey ?? string.Empty);
                HttpContext.Session.SetString("UserName", result.Name ?? string.Empty);
                HttpContext.Session.SetString("UserEmail", result.Email ?? string.Empty);

                return RedirectToAction("Index", "Home");
            }
            catch (UnauthorizedAccessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(request);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(request);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Unable to connect to the server. Please try again later.");
                return View(request);
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterRequest());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            try
            {
                var result = await _authApiClient.RegisterAsync(request);

                HttpContext.Session.SetString("JwtToken", result.Token ?? string.Empty);
                HttpContext.Session.SetString("DynamicKey", result.EncryptionKey ?? string.Empty);
                HttpContext.Session.SetString("UserName", result.Name ?? string.Empty);
                HttpContext.Session.SetString("UserEmail", result.Email ?? string.Empty);

                return RedirectToAction("Index", "Home");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(request);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Unable to connect to the server. Please try again later.");
                return View(request);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var jwt = HttpContext.Session.GetString("JwtToken");
            var key = HttpContext.Session.GetString("DynamicKey");

            if (string.IsNullOrEmpty(jwt) || string.IsNullOrEmpty(key))
                return RedirectToAction("Login");

            try
            {
                var profile = await _authApiClient.GetProfileAsync<UserProfileResponse>(jwt, key);
                return View(profile);
            }
            catch
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}