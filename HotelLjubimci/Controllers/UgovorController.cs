using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelLjubimci.Models;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlasePristupaPodacima;
using HotelLjubimci.PoslovnaLogika.Obracun;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using System.Text.RegularExpressions;

namespace HotelLjubimci.Controllers
{
    [Authorize]
    public class UgovorController : Controller
    {
        private readonly ObracunPoslovneLogike _obracun;

        private readonly UgovorPristupPodacima _ugovorPodaci = new();
        private readonly LjubimacPristupPodacima _ljubimacPodaci = new();
        private readonly VlasnikPristupPodacima _vlasnikPodaci = new();
        private readonly TipSmestajaPristupPodacima _tipPodaci = new();
        private readonly KorisnikPristupPodacima _korisnikPodaci = new();
        private readonly UslugaPristupPodacima _uslugaPodaci = new();

        public UgovorController(ObracunPoslovneLogike obracun)
        {
            _obracun = obracun;
        }

        public IActionResult Index(DateTime? datumOd, DateTime? datumDo)
        {
            if (datumOd.HasValue && datumDo.HasValue &&
                datumOd.Value.Date > datumDo.Value.Date)
            {
                ModelState.AddModelError(
                    "",
                    "Početni datum ne može biti nakon završnog datuma.");
            }

            var ugovori = _ugovorPodaci.UcitajFiltrirano(
                datumOd, datumDo);

            var ljubimci = _ljubimacPodaci.UcitajSve();

            UgovorListaViewModel model = new UgovorListaViewModel
            {
                Ugovori = ugovori,
                DatumOd = datumOd,
                DatumDo = datumDo,
                ImenaLjubimaca = ljubimci.ToDictionary(
                    l => l.LjubimacID,
                    l => l.Ime)
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Detalji(int id)
        {
            var ugovor = _ugovorPodaci.UcitajPoID(id);

            if (ugovor == null)
                return NotFound();

            var ljubimac = _ljubimacPodaci.UcitajPoID(
                ugovor.LjubimacID);

            if (ljubimac == null)
                return NotFound("Ljubimac nije pronađen.");

            var vlasnik = _vlasnikPodaci.UcitajPoID(
                ljubimac.VlasnikID);

            var tip = _tipPodaci.UcitajSve()
                .FirstOrDefault(t =>
                    t.TipSmestajaID == ugovor.TipSmestajaID);

            var korisnik = _korisnikPodaci.UcitajSve()
                .FirstOrDefault(k =>
                    k.KorisnikID == ugovor.KorisnikID);

            if (vlasnik == null || tip == null || korisnik == null)
                return NotFound("Nedostaju povezani podaci ugovora.");

            var model = new UgovorDetaljiViewModel
            {
                Ugovor = ugovor,
                Ljubimac = ljubimac,
                Vlasnik = vlasnik,
                TipSmestaja = tip,
                Korisnik = korisnik,
                Stavke = _ugovorPodaci.UcitajStavke(id)
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Obrisi(int id)
        {
            var ugovor = _ugovorPodaci.UcitajPoID(id);

            if (ugovor == null)
                return NotFound();

            var ljubimac = _ljubimacPodaci.UcitajPoID(
                ugovor.LjubimacID);

            ViewBag.ImeLjubimca = ljubimac?.Ime ?? "Nepoznat ljubimac";

            return View(ugovor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PotvrdiBrisanje(int id)
        {
            try
            {
                _ugovorPodaci.ObrisiUgovor(id);

                TempData["Poruka"] = "Ugovor je uspešno obrisan.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Greska"] =
                    "Greška prilikom brisanja ugovora: " + ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Izmeni(int id)
        {
            var ugovor = _ugovorPodaci.UcitajPoID(id);

            if (ugovor == null)
                return NotFound();

            UgovorViewModel model = new UgovorViewModel
            {
                Ugovor = ugovor,
                IzabraneUsluge = _ugovorPodaci
                    .UcitajStavke(id)
                    .Select(s => s.UslugaID)
                    .ToList()
            };

            PopuniListe(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Izmeni(UgovorViewModel model)
        {
            // Polja za unos novog ljubimca i vlasnika ne koriste se pri izmeni.
            ModelState.Remove("NoviLjubimac.Ime");
            ModelState.Remove("NoviLjubimac.Vrsta");
            ModelState.Remove("NoviLjubimac.Rasa");
            ModelState.Remove("NoviLjubimac.Pol");
            ModelState.Remove("NoviLjubimac.StarostUMesecima");
            ModelState.Remove("NoviLjubimac.Napomena");

            ModelState.Remove("NoviVlasnik.Ime");
            ModelState.Remove("NoviVlasnik.Prezime");
            ModelState.Remove("NoviVlasnik.Telefon");
            ModelState.Remove("NoviVlasnik.Email");
            ModelState.Remove("NoviVlasnik.Adresa");

            ModelState.Remove("IzabraniVlasnikID");

            if (model.Ugovor.DatumPreuzimanja <=
                model.Ugovor.DatumPrijema)
            {
                ModelState.AddModelError(
                    "Ugovor.DatumPreuzimanja",
                    "Datum preuzimanja mora biti nakon datuma prijema.");
            }

            if (model.Ugovor.KorisnikID <= 0)
            {
                ModelState.AddModelError(
                    "Ugovor.KorisnikID",
                    "Izaberite zaposlenog koji sastavlja ugovor.");
            }

            if (model.Ugovor.TipSmestajaID <= 0)
            {
                ModelState.AddModelError(
                    "Ugovor.TipSmestajaID",
                    "Izaberite tip smeštaja.");
            }

            // Ako se koristi postojeći ljubimac,
            // podaci za unos novog ljubimca nisu obavezni.
            if (model.NacinUnosaLjubimca == "Postojeci")
            {
                ModelState.Remove("NoviLjubimac.Ime");
                ModelState.Remove("NoviLjubimac.Vrsta");
                ModelState.Remove("NoviLjubimac.StarostUMesecima");
            }

            // Ako se koristi postojeći vlasnik,
            // podaci za novog vlasnika nisu obavezni.

            if (model.NacinUnosaVlasnika == "Postojeci")
            {
                ModelState.Remove("NoviVlasnik.Ime");
                ModelState.Remove("NoviVlasnik.Prezime");
                ModelState.Remove("NoviVlasnik.Telefon");
                ModelState.Remove("NoviVlasnik.Email");
            }

            if (!ModelState.IsValid)
            {
                PopuniListe(model);
                return View(model);
            }

            try
            {
                // Proveravamo da ugovor zaista postoji.
                var postojeciUgovor =
                    _ugovorPodaci.UcitajPoID(model.Ugovor.UgovorID);

                if (postojeciUgovor == null)
                    return NotFound();

                // Ljubimac se ne menja prilikom izmene ugovora.
                model.Ugovor.LjubimacID =
                    postojeciUgovor.LjubimacID;

                model.Ugovor.BrojDana =
                    (model.Ugovor.DatumPreuzimanja -
                     model.Ugovor.DatumPrijema).Days;

                var sveUsluge = _uslugaPodaci.UcitajSve();

                List<StavkaUgovora> stavke = new();

                foreach (int uslugaID in
                    (model.IzabraneUsluge ?? new List<int>()).Distinct())
                {
                    var usluga = sveUsluge.FirstOrDefault(
                        u => u.UslugaID == uslugaID);

                    if (usluga == null)
                        throw new Exception(
                            "Izabrana usluga ne postoji u bazi.");

                    stavke.Add(new StavkaUgovora
                    {
                        UgovorID = model.Ugovor.UgovorID,
                        UslugaID = usluga.UslugaID,
                        NazivUsluge = usluga.Naziv,
                        Kolicina = 1,
                        JedinicnaCena = usluga.Cena,
                        IznosStavke = usluga.Cena
                    });
                }

                model.Ugovor.UkupnoDodatneUsluge =
                    stavke.Sum(s => s.IznosStavke);

                var tip = _tipPodaci.UcitajSve()
                    .FirstOrDefault(
                        t => t.TipSmestajaID == model.Ugovor.TipSmestajaID);

                if (tip == null)
                    throw new Exception(
                        "Izabrani tip smeštaja ne postoji.");

                model.Ugovor.CenaPoDanu = tip.CenaPoDanu;

                await _obracun.ObracunajUgovorAsync(model.Ugovor);

                _ugovorPodaci.IzmeniUgovor(
                    model.Ugovor, stavke);

                TempData["Poruka"] =
                    "Ugovor je uspešno izmenjen.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "Greška prilikom izmene ugovora: " + ex.Message);

                PopuniListe(model);
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult StampajSpisak(
            DateTime? datumOd,
            DateTime? datumDo)
        {
            if (datumOd.HasValue && datumDo.HasValue &&
                datumOd.Value.Date > datumDo.Value.Date)
            {
                TempData["Greska"] =
                    "Početni datum ne može biti nakon završnog datuma.";

                return RedirectToAction(nameof(Index));
            }

            var ugovori = _ugovorPodaci.UcitajFiltrirano(
                datumOd, datumDo);

            var ljubimci = _ljubimacPodaci.UcitajSve();

            var model = new UgovorListaViewModel
            {
                Ugovori = ugovori,
                DatumOd = datumOd,
                DatumDo = datumDo,
                ImenaLjubimaca = ljubimci.ToDictionary(
                    l => l.LjubimacID,
                    l => l.Ime)
            };

            return View("StampajSpisak", model);
        }


        // ŠTAMPA POJEDINAČNOG UGOVORA
        [HttpGet]
        public IActionResult Stampaj(int id)
        {
            var ugovor = _ugovorPodaci.UcitajPoID(id);

            if (ugovor == null)
                return NotFound();

            var ljubimac = _ljubimacPodaci.UcitajPoID(
                ugovor.LjubimacID);

            if (ljubimac == null)
                return NotFound("Ljubimac nije pronađen.");

            var vlasnik = _vlasnikPodaci.UcitajPoID(
                ljubimac.VlasnikID);

            var tip = _tipPodaci.UcitajSve()
                .FirstOrDefault(t =>
                    t.TipSmestajaID == ugovor.TipSmestajaID);

            var korisnik = _korisnikPodaci.UcitajSve()
                .FirstOrDefault(k =>
                    k.KorisnikID == ugovor.KorisnikID);

            if (vlasnik == null || tip == null || korisnik == null)
                return NotFound("Nedostaju povezani podaci ugovora.");

            var model = new UgovorDetaljiViewModel
            {
                Ugovor = ugovor,
                Ljubimac = ljubimac,
                Vlasnik = vlasnik,
                TipSmestaja = tip,
                Korisnik = korisnik,
                Stavke = _ugovorPodaci.UcitajStavke(id)
            };

            return View("Stampaj", model);
        }

        [HttpGet]
        public IActionResult Dodaj()
        {
            UgovorViewModel model = new UgovorViewModel();

            model.Ugovor.DatumPrijema = DateTime.Today;
            model.Ugovor.DatumPreuzimanja = DateTime.Today.AddDays(1);

            PopuniListe(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Dodaj(UgovorViewModel model)
        {
            try
            {

                if (model.NacinUnosaLjubimca != "Postojeci" &&
    model.NacinUnosaLjubimca != "Novi")
                {
                    ModelState.AddModelError(
                        "NacinUnosaLjubimca",
                        "Izaberite način unosa ljubimca.");
                }

                if (model.NacinUnosaVlasnika != "Postojeci" &&
                    model.NacinUnosaVlasnika != "Novi")
                {
                    if (model.NacinUnosaLjubimca == "Novi")
                    {
                        ModelState.AddModelError(
                            "NacinUnosaVlasnika",
                            "Izaberite način unosa vlasnika.");
                    }
                }

                if (model.NacinUnosaLjubimca == "Postojeci")
                {
                    ModelState.Remove("NoviLjubimac.Ime");
                    ModelState.Remove("NoviLjubimac.Vrsta");
                    ModelState.Remove("NoviLjubimac.Rasa");
                    ModelState.Remove("NoviLjubimac.Pol");
                    ModelState.Remove("NoviLjubimac.StarostUMesecima");
                    ModelState.Remove("NoviLjubimac.Napomena");

                    ModelState.Remove("NacinUnosaVlasnika");
                    ModelState.Remove("IzabraniVlasnikID");

                    ModelState.Remove("NoviVlasnik.Ime");
                    ModelState.Remove("NoviVlasnik.Prezime");
                    ModelState.Remove("NoviVlasnik.Telefon");
                    ModelState.Remove("NoviVlasnik.Email");
                    ModelState.Remove("NoviVlasnik.Adresa");
                }
                else if (model.NacinUnosaLjubimca == "Novi")
                {
                    
                    ModelState.Remove("Ugovor.LjubimacID");

                    if (model.NacinUnosaVlasnika == "Postojeci")
                    {
                        ModelState.Remove("NoviVlasnik.Ime");
                        ModelState.Remove("NoviVlasnik.Prezime");
                        ModelState.Remove("NoviVlasnik.Telefon");
                        ModelState.Remove("NoviVlasnik.Email");
                        ModelState.Remove("NoviVlasnik.Adresa");
                    }
                    else if (model.NacinUnosaVlasnika == "Novi")
                    {
                        ModelState.Remove("IzabraniVlasnikID");
                    }
                }


                // Provera datuma boravka.
                if (model.Ugovor.DatumPrijema == default)
                {
                    ModelState.AddModelError(
                        "Ugovor.DatumPrijema",
                        "Datum prijema je obavezan.");
                }

                if (model.Ugovor.DatumPreuzimanja == default)
                {
                    ModelState.AddModelError(
                        "Ugovor.DatumPreuzimanja",
                        "Datum preuzimanja je obavezan.");
                }

                if (model.Ugovor.DatumPreuzimanja <=
                    model.Ugovor.DatumPrijema)
                {
                    ModelState.AddModelError(
                        "Ugovor.DatumPreuzimanja",
                        "Datum preuzimanja mora biti nakon datuma prijema.");
                }

                if (model.Ugovor.TipSmestajaID <= 0)
                {
                    ModelState.AddModelError(
                        "Ugovor.TipSmestajaID",
                        "Izaberite tip smeštaja.");
                }

                if (model.Ugovor.KorisnikID <= 0)
                {
                    ModelState.AddModelError(
                        "Ugovor.KorisnikID",
                        "Izaberite odgovorno lice.");
                }

               
                Vlasnik? noviVlasnik = null;
                Ljubimac? noviLjubimac = null;

                if (model.NacinUnosaLjubimca == "Postojeci")
                {
                    Ljubimac? postojeciLjubimac =
                        _ljubimacPodaci.UcitajPoID(model.Ugovor.LjubimacID);

                    if (postojeciLjubimac == null)
                    {
                        ModelState.AddModelError(
                            "Ugovor.LjubimacID",
                            "Izabrani ljubimac ne postoji u bazi.");
                    }
                    else
                    {
                       
                        model.Ugovor.LjubimacID = postojeciLjubimac.LjubimacID;
                    }
                }
                else if (model.NacinUnosaLjubimca == "Novi")
                {
                    noviLjubimac = model.NoviLjubimac;

                    if (string.IsNullOrWhiteSpace(noviLjubimac.Ime))
                        ModelState.AddModelError("NoviLjubimac.Ime", "Unesite ime ljubimca.");

                    if (string.IsNullOrWhiteSpace(noviLjubimac.Vrsta))
                        ModelState.AddModelError("NoviLjubimac.Vrsta", "Unesite vrstu ljubimca.");

                    if (model.NacinUnosaVlasnika == "Postojeci")
                    {
                        Vlasnik? postojeciVlasnik =
                            _vlasnikPodaci.UcitajPoID(model.IzabraniVlasnikID);

                        if (postojeciVlasnik == null)
                        {
                            ModelState.AddModelError(
                                "IzabraniVlasnikID",
                                "Izaberite postojećeg vlasnika.");
                        }
                        else
                        {
                            noviLjubimac.VlasnikID = postojeciVlasnik.VlasnikID;
                        }
                    }
                    else if (model.NacinUnosaVlasnika == "Novi")
                    {
                        noviVlasnik = model.NoviVlasnik;

                        if (string.IsNullOrWhiteSpace(noviVlasnik.Ime))
                            ModelState.AddModelError("NoviVlasnik.Ime", "Unesite ime vlasnika.");

                        if (string.IsNullOrWhiteSpace(noviVlasnik.Prezime))
                            ModelState.AddModelError("NoviVlasnik.Prezime", "Unesite prezime vlasnika.");

                        if (string.IsNullOrWhiteSpace(noviVlasnik.Telefon))
                            ModelState.AddModelError("NoviVlasnik.Telefon", "Unesite telefon vlasnika.");

                        if (!string.IsNullOrWhiteSpace(noviVlasnik.Telefon) && !Regex.IsMatch(
                                noviVlasnik.Telefon.Trim(), @"^\+?[0-9\s\-\/()]{6,20}$"))
                        {
                            ModelState.AddModelError(
                                "NoviVlasnik.Telefon",
                                "Telefon može sadržati samo brojeve, razmake i znakove +, -, / i zagrade.");
                        }

                        if (!string.IsNullOrWhiteSpace(noviVlasnik.Email) &&
                            !Regex.IsMatch(
                                noviVlasnik.Email.Trim(),
                                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                        {
                            ModelState.AddModelError(
                                "NoviVlasnik.Email",
                                "Unesite ispravnu e-mail adresu.");
                        }
                    }
                    else
                    {
                        ModelState.AddModelError(
                            "NacinUnosaVlasnika",
                            "Izaberite način unosa vlasnika.");
                    }
                }
                else
                {
                    ModelState.AddModelError(
                        "NacinUnosaLjubimca",
                        "Izaberite način unosa ljubimca.");
                }

                if (!ModelState.IsValid)
                {
                    PopuniListe(model);
                    return View(model);
                }

                // Izračunavanje broja dana.
                model.Ugovor.BrojDana =
                    (model.Ugovor.DatumPreuzimanja -
                     model.Ugovor.DatumPrijema).Days;

                // Učitavanje izabranih dodatnih usluga iz baze.
                var sveUsluge = _uslugaPodaci.UcitajSve();

                List<StavkaUgovora> stavke = new List<StavkaUgovora>();

                foreach (int uslugaID in model.IzabraneUsluge.Distinct())
                {
                    var usluga = sveUsluge.FirstOrDefault(
                        u => u.UslugaID == uslugaID);

                    if (usluga == null)
                        throw new Exception("Jedna od izabranih usluga ne postoji u bazi.");

                    stavke.Add(new StavkaUgovora
                    {
                        UslugaID = usluga.UslugaID,
                        NazivUsluge = usluga.Naziv,
                        Kolicina = 1,
                        JedinicnaCena = usluga.Cena,
                        IznosStavke = usluga.Cena
                    });
                }

                model.Ugovor.UkupnoDodatneUsluge =
                    stavke.Sum(s => s.IznosStavke);

                // Preuzimanje cene iz izabranog tipa smeštaja.
                var tipovi = _tipPodaci.UcitajSve();

                var tip = tipovi.FirstOrDefault(
                    t => t.TipSmestajaID == model.Ugovor.TipSmestajaID);

                if (tip == null)
                    throw new Exception("Izabrani tip smeštaja ne postoji u bazi.");

                model.Ugovor.CenaPoDanu = tip.CenaPoDanu;

                // Obračun poslovnog pravila preko REST API servisa.
                await _obracun.ObracunajUgovorAsync(model.Ugovor);

                _ugovorPodaci.DodajUgovorSaNovimPodacima(
                    model.Ugovor,
                    stavke,
                    noviVlasnik,
                    noviLjubimac);

                TempData["Poruka"] = "Ugovor je uspešno sačuvan.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "Greška prilikom čuvanja ugovora: " + ex.Message);

                PopuniListe(model);
                return View(model);
            }
        }

        private void PopuniListe(UgovorViewModel model)
        {
            model.Ljubimci = _ljubimacPodaci.UcitajSve()
                .Select(l => new SelectListItem
                {
                    Value = l.LjubimacID.ToString(),
                    Text = l.Ime + " (" + l.Vrsta + ")"
                }).ToList();

            model.Vlasnici = _vlasnikPodaci.UcitajSve()
                .Select(v => new SelectListItem
                {
                    Value = v.VlasnikID.ToString(),
                    Text = v.Ime + " " + v.Prezime + " - " + v.Telefon
                }).ToList();

            model.TipoviSmestaja = _tipPodaci.UcitajSve()
                .Select(t => new SelectListItem
                {
                    Value = t.TipSmestajaID.ToString(),
                    Text = t.Naziv + " - " +
                           t.CenaPoDanu.ToString("N2") + " RSD/dan"
                }).ToList();

            model.Korisnici = _korisnikPodaci.UcitajSve()
                .Select(k => new SelectListItem
                {
                    Value = k.KorisnikID.ToString(),
                    Text = k.Ime + " " + k.Prezime
                }).ToList();

            model.Usluge = _uslugaPodaci.UcitajSve()
                .Select(u => new SelectListItem
                {
                    Value = u.UslugaID.ToString(),
                    Text = u.Naziv + " - " + u.Cena.ToString("N2") + " RSD"
                }).ToList();
        }
    }
}