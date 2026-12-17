using System.Security.Claims;
using HotelLjubimci.Models;
using HotelLjubimci.Servisi;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelLjubimci.Controllers
{
    public class LoginController : Controller
    {
        private readonly AutentifikacijaServis _autentifikacija;

        public LoginController(AutentifikacijaServis autentifikacija)
        {
            _autentifikacija = autentifikacija;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index(string? povratnaAdresa = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewBag.PovratnaAdresa = povratnaAdresa;

            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            LoginViewModel model,
            string? povratnaAdresa = null)
        {
            if (!ModelState.IsValid)
                return View(model);

            var korisnik = _autentifikacija.PrijaviKorisnika(
                model.KorisnickoIme,
                model.Lozinka);

            if (korisnik == null)
            {
                ModelState.AddModelError(
                    "",
                    "Korisničko ime ili lozinka nisu ispravni.");

                return View(model);
            }

            var tvrdnje = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    korisnik.KorisnikID.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    korisnik.Ime + " " + korisnik.Prezime),

                new Claim(
                    ClaimTypes.Role,
                    korisnik.Uloga)
            };

            var identitet = new ClaimsIdentity(
                tvrdnje,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identitet);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            if (!string.IsNullOrWhiteSpace(povratnaAdresa) &&
                Url.IsLocalUrl(povratnaAdresa))
            {
                return LocalRedirect(povratnaAdresa);
            }

            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Odjava()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Index));
        }
    }
}