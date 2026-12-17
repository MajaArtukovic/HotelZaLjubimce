
using System;
using System.Linq;
using HotelLjubimci.Models;
using HotelLjubimci.Servisi;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelLjubimci.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class KorisnikController : Controller
    {
        private readonly UpravljanjeKorisnicimaServis _korisniciServis;

        public KorisnikController(
            UpravljanjeKorisnicimaServis korisniciServis)
        {
            _korisniciServis = korisniciServis;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var korisnici = _korisniciServis.UcitajSve()
                .Select(k => new KorisnikListaViewModel
                {
                    KorisnikID = k.KorisnikID,
                    Ime = k.Ime,
                    Prezime = k.Prezime,
                    KorisnickoIme = k.KorisnickoIme,
                    Uloga = k.Uloga
                })
                .ToList();

            return View(korisnici);
        }

        [HttpGet]
        public IActionResult Dodaj()
        {
            return View(new KorisnikKreiranjeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Dodaj(KorisnikKreiranjeViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                bool uspesno = _korisniciServis.KreirajKorisnika(
                    model.Ime,
                    model.Prezime,
                    model.KorisnickoIme,
                    model.Lozinka,
                    model.Uloga);

                if (!uspesno)
                {
                    ModelState.AddModelError(
                        "KorisnickoIme",
                        "Korisničko ime već postoji. Izaberite drugo.");

                    return View(model);
                }

                TempData["Poruka"] =
                    "Korisnički nalog je uspešno kreiran.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "Greška prilikom kreiranja korisnika: " + ex.Message);

                return View(model);
            }
        }
    }
}
