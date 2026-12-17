
using Microsoft.EntityFrameworkCore;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using System.Collections.Generic;

namespace HotelLjubimci.Podaci.EntityFramework
{
    public class HotelLjubimciKontekst : DbContext
    {
        public HotelLjubimciKontekst()
        {
        }

        public HotelLjubimciKontekst(
            DbContextOptions<HotelLjubimciKontekst> opcije)
            : base(opcije)
        {
        }

        public DbSet<Vlasnik> Vlasnici { get; set; }
        public DbSet<Ljubimac> Ljubimci { get; set; }
        public DbSet<Korisnik> Korisnici { get; set; }
        public DbSet<TipSmestaja> TipoviSmestaja { get; set; }
        public DbSet<Ugovor> Ugovori { get; set; }
        public DbSet<Usluga> Usluge { get; set; }
        public DbSet<StavkaUgovora> StavkeUgovora { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder opcije)
        {
            if (!opcije.IsConfigured)
            {
                opcije.UseSqlServer(
                    DBKonekcija.VratiKonekcioniString());
            }
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vlasnik>().ToTable("Vlasnik");
            modelBuilder.Entity<Ljubimac>().ToTable("Ljubimac");
            modelBuilder.Entity<Korisnik>().ToTable("Korisnik");
            modelBuilder.Entity<TipSmestaja>().ToTable("TipSmestaja");
            modelBuilder.Entity<Ugovor>().ToTable("Ugovor");
            modelBuilder.Entity<Usluga>().ToTable("Usluga");
            modelBuilder.Entity<StavkaUgovora>().ToTable("StavkaUgovora");

            modelBuilder.Entity<Vlasnik>().HasKey(x => x.VlasnikID);
            modelBuilder.Entity<Ljubimac>().HasKey(x => x.LjubimacID);
            modelBuilder.Entity<Korisnik>().HasKey(x => x.KorisnikID);
            modelBuilder.Entity<TipSmestaja>().HasKey(x => x.TipSmestajaID);
            modelBuilder.Entity<Ugovor>().HasKey(x => x.UgovorID);
            modelBuilder.Entity<Usluga>().HasKey(x => x.UslugaID);
            modelBuilder.Entity<StavkaUgovora>().HasKey(x => x.StavkaUgovoraID);

            // Vlasnik 1:N Ljubimac
            modelBuilder.Entity<Ljubimac>()
                .HasOne(x => x.Vlasnik)
                .WithMany(x => x.Ljubimci)
                .HasForeignKey(x => x.VlasnikID)
                .OnDelete(DeleteBehavior.NoAction);

            // Ljubimac 1:N Ugovor
            modelBuilder.Entity<Ugovor>()
                .HasOne(x => x.Ljubimac)
                .WithMany(x => x.Ugovori)
                .HasForeignKey(x => x.LjubimacID)
                .OnDelete(DeleteBehavior.NoAction);

            // TipSmestaja 1:N Ugovor
            modelBuilder.Entity<Ugovor>()
                .HasOne(x => x.TipSmestaja)
                .WithMany(x => x.Ugovori)
                .HasForeignKey(x => x.TipSmestajaID)
                .OnDelete(DeleteBehavior.NoAction);

            // Korisnik 1:N Ugovor
            modelBuilder.Entity<Ugovor>()
                .HasOne(x => x.Korisnik)
                .WithMany(x => x.Ugovori)
                .HasForeignKey(x => x.KorisnikID)
                .OnDelete(DeleteBehavior.NoAction);

            // Ugovor 1:N StavkaUgovora
            modelBuilder.Entity<StavkaUgovora>()
                .HasOne(x => x.Ugovor)
                .WithMany(x => x.StavkeUgovora)
                .HasForeignKey(x => x.UgovorID)
                .OnDelete(DeleteBehavior.NoAction);

            // Usluga 1:N StavkaUgovora
            modelBuilder.Entity<StavkaUgovora>()
                .HasOne(x => x.Usluga)
                .WithMany(x => x.StavkeUgovora)
                .HasForeignKey(x => x.UslugaID)
                .OnDelete(DeleteBehavior.NoAction);

            base.OnModelCreating(modelBuilder);
        }
    }
}
