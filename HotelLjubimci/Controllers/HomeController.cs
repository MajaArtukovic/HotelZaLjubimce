
using HotelLjubimci.Models;
using HotelLjubimci.Podaci.KlasePristupaPodacimaEF;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.PoslovnaLogika.Obracun;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

namespace HotelLjubimci.Controllers
{
    public class HomeController : Controller
    {
        private readonly ObracunPoslovneLogike _obracun;

        public HomeController(ObracunPoslovneLogike obracun)
        {
            _obracun = obracun;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult TestEntityFramework()
        {
            try
            {
                UgovorEFPristupPodacima pristup =
                    new UgovorEFPristupPodacima();

                var ugovori = pristup.UcitajSve();

                StringBuilder rezultat = new StringBuilder();

                rezultat.AppendLine("TEST ENTITY FRAMEWORK CORE");
                rezultat.AppendLine("--------------------------");
                rezultat.AppendLine(
                    $"Broj ucitanih ugovora: {ugovori.Count}");

                rezultat.AppendLine();
                rezultat.AppendLine("UCITANI UGOVORI:");

                foreach (var ugovor in ugovori)
                {
                    rezultat.AppendLine(
                        $"Ugovor ID: {ugovor.UgovorID} | " +
                        $"Datum prijema: {ugovor.DatumPrijema:dd.MM.yyyy}");
                }

                return Content(
                    rezultat.ToString(),
                    "text/plain; charset=utf-8");
            }
            catch (Exception ex)
            {
                return Content(
                    "GRESKA PRI POVEZIVANJU SA BAZOM:\n" +
                    ex.Message +
                    "\n" +
                    ex.InnerException?.Message,
                    "text/plain; charset=utf-8");
            }
        }

        // Privremeni test kompletnog obračuna
        public async Task<IActionResult> TestObracun()
        {
            try
            {
                StringBuilder rezultat = new StringBuilder();

                rezultat.AppendLine("TEST POSLOVNE LOGIKE");
                rezultat.AppendLine("--------------------");

                // TEST 1: Boravak od 5 dana
                Ugovor ugovor1 = new Ugovor
                {
                    BrojDana = 5,
                    CenaPoDanu = 1000m,
                    UkupnoDodatneUsluge = 500m
                };

                await _obracun.ObracunajUgovorAsync(ugovor1);

                rezultat.AppendLine();
                rezultat.AppendLine("TEST 1 - BORAVAK 5 DANA");
                rezultat.AppendLine(
                    $"Cena smestaja: {ugovor1.CenaSmestaja} RSD");
                rezultat.AppendLine(
                    $"Dodatne usluge: {ugovor1.UkupnoDodatneUsluge} RSD");
                rezultat.AppendLine(
                    $"Ukupan iznos: {ugovor1.UkupanIznos} RSD");
                rezultat.AppendLine(
                    $"Popust: {ugovor1.IznosPopusta} RSD");
                rezultat.AppendLine(
                    $"Za placanje: {ugovor1.IznosZaPlacanje} RSD");

                // TEST 2: Boravak od 6 dana
                Ugovor ugovor2 = new Ugovor
                {
                    BrojDana = 6,
                    CenaPoDanu = 1000m,
                    UkupnoDodatneUsluge = 500m
                };

                await _obracun.ObracunajUgovorAsync(ugovor2);

                rezultat.AppendLine();
                rezultat.AppendLine("TEST 2 - BORAVAK 6 DANA");
                rezultat.AppendLine(
                    $"Cena smestaja: {ugovor2.CenaSmestaja} RSD");
                rezultat.AppendLine(
                    $"Dodatne usluge: {ugovor2.UkupnoDodatneUsluge} RSD");
                rezultat.AppendLine(
                    $"Ukupan iznos: {ugovor2.UkupanIznos} RSD");
                rezultat.AppendLine(
                    $"Popust: {ugovor2.IznosPopusta} RSD");
                rezultat.AppendLine(
                    $"Za placanje: {ugovor2.IznosZaPlacanje} RSD");

                return Content(
                    rezultat.ToString(),
                    "text/plain; charset=utf-8");
            }
            catch (Exception ex)
            {
                return Content(
                    "GRESKA PRI TESTIRANJU OBRACUNA:\n\n" +
                    ex.ToString(),
                    "text/plain; charset=utf-8");
            }
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new GreskaViewModel
            {
                RequestId = Activity.Current?.Id ??
                            HttpContext.TraceIdentifier
            });
        }
    }
}
