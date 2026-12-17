
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HotelLjubimci.Podaci.KlasePodataka;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelLjubimci.Models
{
    public class UgovorViewModel
    {
        public Ugovor Ugovor { get; set; } = new Ugovor();

        public List<int> IzabraneUsluge { get; set; } = new();

        public List<SelectListItem> Ljubimci { get; set; } = new();
        public List<SelectListItem> Vlasnici { get; set; } = new();
        public List<SelectListItem> TipoviSmestaja { get; set; } = new();
        public List<SelectListItem> Korisnici { get; set; } = new();
        public List<SelectListItem> Usluge { get; set; } = new();

        public string NacinUnosaLjubimca { get; set; } = "Postojeci";
        public string NacinUnosaVlasnika { get; set; } = "Postojeci";

        public Ljubimac NoviLjubimac { get; set; } = new Ljubimac();
        public Vlasnik NoviVlasnik { get; set; } = new Vlasnik();

        [Range(1, int.MaxValue, ErrorMessage = "Izaberite postojećeg vlasnika.")]
        public int IzabraniVlasnikID { get; set; }

        public string? Poruka { get; set; }
    }
}
