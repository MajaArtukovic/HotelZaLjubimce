
using System;
using System.Threading.Tasks;
using HotelLjubimci.PoslovnaLogika.Servisi;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlasePristupaPodacima;

namespace HotelLjubimci.PoslovnaLogika.Obracun
{
    public class ObracunPoslovneLogike
    {
        private readonly PoslovnoPraviloServis _poslovnoPraviloServis;
        private readonly TipSmestajaPristupPodacima _tipSmestajaRepo;

        public ObracunPoslovneLogike(
            PoslovnoPraviloServis poslovnoPraviloServis,
            TipSmestajaPristupPodacima tipSmestajaRepo)
        {
            _poslovnoPraviloServis = poslovnoPraviloServis;
            _tipSmestajaRepo = tipSmestajaRepo;
        }

        public async Task<Ugovor> ObracunajUgovorAsync(Ugovor ugovor)
        {
            if (ugovor == null)
            {
                throw new ArgumentNullException(nameof(ugovor));
            }

            if (ugovor.BrojDana <= 0)
            {
                throw new ArgumentException(
                    "Broj dana boravka mora biti veći od nule.");
            }

            // Učitavanje tipa smeštaja iz baze podataka
            var tipSmestaja =
                _tipSmestajaRepo.UcitajPoID(ugovor.TipSmestajaID);

            if (tipSmestaja == null)
            {
                throw new ArgumentException(
                    "Izabrani tip smeštaja ne postoji.");
            }

            // Cena po danu preuzima se direktno iz baze
            ugovor.CenaPoDanu = tipSmestaja.CenaPoDanu;

            if (ugovor.CenaPoDanu < 0 ||
                ugovor.UkupnoDodatneUsluge < 0)
            {
                throw new ArgumentException(
                    "Cene ne mogu biti negativne.");
            }

            // Učitavanje parametara poslovnog pravila putem REST servisa
            var parametri =
                await _poslovnoPraviloServis.UcitajParametreAsync();

            // Osnovna cena smeštaja
            decimal cenaSmestaja =
                ugovor.BrojDana * ugovor.CenaPoDanu;

            // Dodatne usluge ne ulaze u obračun popusta
            decimal ukupnoDodatneUsluge =
                ugovor.UkupnoDodatneUsluge;

            // Provera poslovnog pravila: boravak duži od X dana
            decimal iznosPopusta = 0;

            if (ugovor.BrojDana > parametri.BrojDanaZaPopust)
            {
                iznosPopusta =
                    cenaSmestaja * parametri.ProcenatPopusta / 100;
            }

            // Konačan obračun
            ugovor.CenaSmestaja = cenaSmestaja;

            ugovor.PopustProcenat =
                iznosPopusta > 0 ? parametri.ProcenatPopusta : 0;

            ugovor.IznosPopusta = iznosPopusta;

            ugovor.UkupanIznos =
                cenaSmestaja + ukupnoDodatneUsluge;

            ugovor.IznosZaPlacanje =
                ugovor.UkupanIznos - iznosPopusta;

            return ugovor;
        }
    }
}
