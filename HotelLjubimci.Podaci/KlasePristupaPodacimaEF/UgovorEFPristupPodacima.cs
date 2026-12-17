
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using HotelLjubimci.Podaci.EntityFramework;
using HotelLjubimci.Podaci.KlasePodataka;

namespace HotelLjubimci.Podaci.KlasePristupaPodacimaEF
{
    public class UgovorEFPristupPodacima
    {
        public List<Ugovor> UcitajSve()
        {
            using HotelLjubimciKontekst kontekst =
                new HotelLjubimciKontekst();

            return kontekst.Ugovori
                .AsNoTracking()
                .Include(u => u.Ljubimac)
                    .ThenInclude(l => l!.Vlasnik)
                .Include(u => u.TipSmestaja)
                .Include(u => u.Korisnik)
                .Include(u => u.StavkeUgovora)
                    .ThenInclude(s => s.Usluga)
                .OrderByDescending(u => u.DatumPrijema)
                .ToList();
        }

        public Ugovor? UcitajPoID(int ugovorID)
        {
            using HotelLjubimciKontekst kontekst =
                new HotelLjubimciKontekst();

            return kontekst.Ugovori
                .AsNoTracking()
                .Include(u => u.Ljubimac)
                    .ThenInclude(l => l!.Vlasnik)
                .Include(u => u.TipSmestaja)
                .Include(u => u.Korisnik)
                .Include(u => u.StavkeUgovora)
                    .ThenInclude(s => s.Usluga)
                .FirstOrDefault(u => u.UgovorID == ugovorID);
        }

        public List<Ugovor> UcitajFiltrirano(
            DateTime? datumOd,
            DateTime? datumDo)
        {
            using HotelLjubimciKontekst kontekst =
                new HotelLjubimciKontekst();

            IQueryable<Ugovor> upit = kontekst.Ugovori
                .AsNoTracking()
                .Include(u => u.Ljubimac)
                .Include(u => u.TipSmestaja)
                .Include(u => u.Korisnik);

            if (datumOd.HasValue)
            {
                upit = upit.Where(
                    u => u.DatumPrijema >= datumOd.Value);
            }

            if (datumDo.HasValue)
            {
                upit = upit.Where(
                    u => u.DatumPrijema <= datumDo.Value);
            }

            return upit
                .OrderByDescending(u => u.DatumPrijema)
                .ToList();
        }
    }
}
