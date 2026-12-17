
using HotelLjubimci.Servisi;

namespace HotelLjubimci.Servisi
{
    public class PocetniKorisniciInicijalizator
    {
        private readonly IConfiguration _konfiguracija;
        private readonly UpravljanjeKorisnicimaServis _korisniciServis;

        public PocetniKorisniciInicijalizator(
            IConfiguration konfiguracija,
            UpravljanjeKorisnicimaServis korisniciServis)
        {
            _konfiguracija = konfiguracija;
            _korisniciServis = korisniciServis;
        }

        public void Inicijalizuj()
        {
            string lozinkaZaposlenog =
                _konfiguracija["PocetniKorisnici:Zaposleni:Lozinka"] ?? "";

            string lozinkaAdministratora =
                _konfiguracija["PocetniKorisnici:Administrator:Lozinka"] ?? "";

            if (string.IsNullOrWhiteSpace(lozinkaZaposlenog) ||
                string.IsNullOrWhiteSpace(lozinkaAdministratora))
            {
                throw new InvalidOperationException(
                    "Nisu podešene lozinke početnih korisnika.");
            }

            _korisniciServis.KreirajKorisnika(
                "Milica",
                "Petrović",
                "milica.petrovic",
                lozinkaZaposlenog,
                "Zaposleni");

            _korisniciServis.KreirajKorisnika(
                "Nikola",
                "Ilić",
                "nikola.ilic",
                lozinkaAdministratora,
                "Administrator");
        }
    }
}
