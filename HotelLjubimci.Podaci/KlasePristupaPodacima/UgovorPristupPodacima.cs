using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelLjubimci.Podaci.DBUtils;
using HotelLjubimci.Podaci.KlasePodataka;
using HotelLjubimci.Podaci.KlaseMapiranja;

namespace HotelLjubimci.Podaci.KlasePristupaPodacima
{
    public class UgovorPristupPodacima : DBTabela
    {
        // UCITAVANJE SVIH UGOVORA
        public List<Ugovor> UcitajSve()
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Ugovor ORDER BY UgovorID DESC");

            List<Ugovor> ugovori = new List<Ugovor>();

            foreach (DataRow red in tabela.Rows)
                ugovori.Add(UgovorMapiranje.Mapiraj(red));

            return ugovori;
        }

        // UCITAVANJE UGOVORA PO ID-U
        public Ugovor? UcitajPoID(int ugovorID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM Ugovor WHERE UgovorID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", ugovorID)
                });

            if (tabela.Rows.Count == 0)
                return null;

            return UgovorMapiranje.Mapiraj(tabela.Rows[0]);
        }

        // UCITAVANJE STAVKI KONKRETNOG UGOVORA
        public List<StavkaUgovora> UcitajStavke(int ugovorID)
        {
            DataTable tabela = UcitajPodatke(
                "SELECT * FROM StavkaUgovora WHERE UgovorID = @ID",
                new SqlParameter[]
                {
                    new SqlParameter("@ID", ugovorID)
                });

            List<StavkaUgovora> stavke = new List<StavkaUgovora>();

            foreach (DataRow red in tabela.Rows)
                stavke.Add(StavkaUgovoraMapiranje.Mapiraj(red));

            return stavke;
        }

        // FILTRIRANJE UGOVORA PO PERIODU
        public List<Ugovor> UcitajFiltrirano(
            DateTime? datumOd, DateTime? datumDo)
        {
            string upit = @"
                SELECT * FROM Ugovor
                WHERE (@DatumOd IS NULL OR DatumPrijema >= @DatumOd)
                AND (@DatumDo IS NULL OR DatumPrijema <= @DatumDo)
                ORDER BY UgovorID DESC";

            DataTable tabela = UcitajPodatke(
                upit,
                new SqlParameter[]
                {
                    new SqlParameter("@DatumOd", (object?)datumOd ?? DBNull.Value),
                    new SqlParameter("@DatumDo", (object?)datumDo ?? DBNull.Value)
                });

            List<Ugovor> ugovori = new List<Ugovor>();

            foreach (DataRow red in tabela.Rows)
                ugovori.Add(UgovorMapiranje.Mapiraj(red));

            return ugovori;
        }

        // DODAVANJE UGOVORA I NJEGOVIH STAVKI
        public int DodajUgovor(
            Ugovor ugovor, List<StavkaUgovora> stavke)
        {
            int noviUgovorID = 0;

            IzvrsiTransakciju((konekcija, transakcija) =>
            {
                string upit = @"
                    INSERT INTO Ugovor
                    (
                        LjubimacID, TipSmestajaID, KorisnikID,
                        DatumPrijema, DatumPreuzimanja, BrojDana,
                        CenaPoDanu, CenaSmestaja, UkupnoDodatneUsluge,
                        UkupanIznos, PopustProcenat, IznosPopusta,
                        IznosZaPlacanje
                    )
                    VALUES
                    (
                        @LjubimacID, @TipSmestajaID, @KorisnikID,
                        @DatumPrijema, @DatumPreuzimanja, @BrojDana,
                        @CenaPoDanu, @CenaSmestaja, @UkupnoDodatneUsluge,
                        @UkupanIznos, @PopustProcenat, @IznosPopusta,
                        @IznosZaPlacanje
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS int);";

                using (SqlCommand komanda =
                    new SqlCommand(upit, konekcija, transakcija))
                {
                    DodajParametreUgovora(komanda, ugovor);

                    noviUgovorID =
                        Convert.ToInt32(komanda.ExecuteScalar());
                }

                DodajStavke(konekcija, transakcija,
                    noviUgovorID, stavke);
            });

            return noviUgovorID;
        }

        // IZMENA UGOVORA I NJEGOVIH STAVKI
        public void IzmeniUgovor(
            Ugovor ugovor, List<StavkaUgovora> stavke)
        {
            IzvrsiTransakciju((konekcija, transakcija) =>
            {
                string upit = @"
                    UPDATE Ugovor SET
                        LjubimacID = @LjubimacID,
                        TipSmestajaID = @TipSmestajaID,
                        KorisnikID = @KorisnikID,
                        DatumPrijema = @DatumPrijema,
                        DatumPreuzimanja = @DatumPreuzimanja,
                        BrojDana = @BrojDana,
                        CenaPoDanu = @CenaPoDanu,
                        CenaSmestaja = @CenaSmestaja,
                        UkupnoDodatneUsluge = @UkupnoDodatneUsluge,
                        UkupanIznos = @UkupanIznos,
                        PopustProcenat = @PopustProcenat,
                        IznosPopusta = @IznosPopusta,
                        IznosZaPlacanje = @IznosZaPlacanje
                    WHERE UgovorID = @UgovorID";

                using (SqlCommand komanda =
                    new SqlCommand(upit, konekcija, transakcija))
                {
                    DodajParametreUgovora(komanda, ugovor);
                    komanda.Parameters.AddWithValue(
                        "@UgovorID", ugovor.UgovorID);

                    int brojIzmenjenih = komanda.ExecuteNonQuery();

                    if (brojIzmenjenih == 0)
                        throw new InvalidOperationException(
                            "Ugovor ne postoji.");
                }

                // Brisanje prethodnih stavki
                using (SqlCommand komanda = new SqlCommand(
                    "DELETE FROM StavkaUgovora WHERE UgovorID = @ID",
                    konekcija, transakcija))
                {
                    komanda.Parameters.AddWithValue(
                        "@ID", ugovor.UgovorID);

                    komanda.ExecuteNonQuery();
                }

                // Unos novih stavki
                DodajStavke(konekcija, transakcija,
                    ugovor.UgovorID, stavke);
            });
        }

        // BRISANJE UGOVORA I NJEGOVIH STAVKI
        public void ObrisiUgovor(int ugovorID)
        {
            IzvrsiTransakciju((konekcija, transakcija) =>
            {
                using (SqlCommand komanda = new SqlCommand(
                    "DELETE FROM StavkaUgovora WHERE UgovorID = @ID",
                    konekcija, transakcija))
                {
                    komanda.Parameters.AddWithValue("@ID", ugovorID);
                    komanda.ExecuteNonQuery();
                }

                using (SqlCommand komanda = new SqlCommand(
                    "DELETE FROM Ugovor WHERE UgovorID = @ID",
                    konekcija, transakcija))
                {
                    komanda.Parameters.AddWithValue("@ID", ugovorID);

                    int brojObrisanih = komanda.ExecuteNonQuery();

                    if (brojObrisanih == 0)
                        throw new InvalidOperationException(
                            "Ugovor ne postoji.");
                }
            });
        }


        public void DodajUgovorSaNovimPodacima(
            Ugovor ugovor,
            List<StavkaUgovora> stavke,
            Vlasnik? noviVlasnik,
            Ljubimac? noviLjubimac)
        {
            IzvrsiTransakciju((konekcija, transakcija) =>
            {
                // 1. Ako je vlasnik nov, prvo ga upisujemo.
                if (noviVlasnik != null)
                {
                    string upitVlasnik = @"
                INSERT INTO Vlasnik
                    (Ime, Prezime, Telefon, Email, Adresa)
                VALUES
                    (@Ime, @Prezime, @Telefon, @Email, @Adresa);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using SqlCommand komandaVlasnik =
                        new SqlCommand(upitVlasnik, konekcija, transakcija);

                    komandaVlasnik.Parameters.Add("@Ime", SqlDbType.NVarChar).Value =
                        noviVlasnik.Ime;
                    komandaVlasnik.Parameters.Add("@Prezime", SqlDbType.NVarChar).Value =
                        noviVlasnik.Prezime;
                    komandaVlasnik.Parameters.Add("@Telefon", SqlDbType.NVarChar).Value =
                        noviVlasnik.Telefon;
                    komandaVlasnik.Parameters.Add("@Email", SqlDbType.NVarChar).Value =
                        (object?)noviVlasnik.Email ?? DBNull.Value;
                    komandaVlasnik.Parameters.Add("@Adresa", SqlDbType.NVarChar).Value =
                        (object?)noviVlasnik.Adresa ?? DBNull.Value;

                    noviVlasnik.VlasnikID =
                        (int)komandaVlasnik.ExecuteScalar()!;
                }

                // 2. Ako je ljubimac nov, povezujemo ga sa vlasnikom i upisujemo.
                if (noviLjubimac != null)
                {
                    if (noviVlasnik != null)
                        noviLjubimac.VlasnikID = noviVlasnik.VlasnikID;

                    string upitLjubimac = @"
                INSERT INTO Ljubimac
                    (VlasnikID, Ime, Vrsta, Rasa, Pol,
                     StarostUMesecima, Napomena)
                VALUES
                    (@VlasnikID, @Ime, @Vrsta, @Rasa, @Pol,
                     @StarostUMesecima, @Napomena);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using SqlCommand komandaLjubimac =
                        new SqlCommand(upitLjubimac, konekcija, transakcija);

                    komandaLjubimac.Parameters.Add("@VlasnikID", SqlDbType.Int).Value =
                        noviLjubimac.VlasnikID;
                    komandaLjubimac.Parameters.Add("@Ime", SqlDbType.NVarChar).Value =
                        noviLjubimac.Ime;
                    komandaLjubimac.Parameters.Add("@Vrsta", SqlDbType.NVarChar).Value =
                        noviLjubimac.Vrsta;
                    komandaLjubimac.Parameters.Add("@Rasa", SqlDbType.NVarChar).Value =
                        (object?)noviLjubimac.Rasa ?? DBNull.Value;
                    komandaLjubimac.Parameters.Add("@Pol", SqlDbType.NVarChar).Value =
                        (object?)noviLjubimac.Pol ?? DBNull.Value;
                    komandaLjubimac.Parameters.Add("@StarostUMesecima", SqlDbType.Int).Value =
                        (object?)noviLjubimac.StarostUMesecima ?? DBNull.Value;
                    komandaLjubimac.Parameters.Add("@Napomena", SqlDbType.NVarChar).Value =
                        (object?)noviLjubimac.Napomena ?? DBNull.Value;

                    noviLjubimac.LjubimacID =
                        (int)komandaLjubimac.ExecuteScalar()!;

                    ugovor.LjubimacID = noviLjubimac.LjubimacID;
                }

                // 3. Upisujemo ugovor.
                string upitUgovor = @"
            INSERT INTO Ugovor
                (LjubimacID, TipSmestajaID, KorisnikID,
                 DatumPrijema, DatumPreuzimanja, BrojDana,
                 CenaPoDanu, CenaSmestaja, UkupnoDodatneUsluge,
                 UkupanIznos, PopustProcenat, IznosPopusta,
                 IznosZaPlacanje)
            VALUES
                (@LjubimacID, @TipSmestajaID, @KorisnikID,
                 @DatumPrijema, @DatumPreuzimanja, @BrojDana,
                 @CenaPoDanu, @CenaSmestaja, @UkupnoDodatneUsluge,
                 @UkupanIznos, @PopustProcenat, @IznosPopusta,
                 @IznosZaPlacanje);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using SqlCommand komandaUgovor =
                    new SqlCommand(upitUgovor, konekcija, transakcija);

                komandaUgovor.Parameters.Add("@LjubimacID", SqlDbType.Int).Value =
                    ugovor.LjubimacID;
                komandaUgovor.Parameters.Add("@TipSmestajaID", SqlDbType.Int).Value =
                    ugovor.TipSmestajaID;
                komandaUgovor.Parameters.Add("@KorisnikID", SqlDbType.Int).Value =
                    ugovor.KorisnikID;
                komandaUgovor.Parameters.Add("@DatumPrijema", SqlDbType.Date).Value =
                    ugovor.DatumPrijema.Date;
                komandaUgovor.Parameters.Add("@DatumPreuzimanja", SqlDbType.Date).Value =
                    ugovor.DatumPreuzimanja.Date;
                komandaUgovor.Parameters.Add("@BrojDana", SqlDbType.Int).Value =
                    ugovor.BrojDana;

                komandaUgovor.Parameters.Add("@CenaPoDanu", SqlDbType.Decimal).Value =
                    ugovor.CenaPoDanu;
                komandaUgovor.Parameters["@CenaPoDanu"].Precision = 10;
                komandaUgovor.Parameters["@CenaPoDanu"].Scale = 2;

                komandaUgovor.Parameters.Add("@CenaSmestaja", SqlDbType.Decimal).Value =
                    ugovor.CenaSmestaja;
                komandaUgovor.Parameters["@CenaSmestaja"].Precision = 10;
                komandaUgovor.Parameters["@CenaSmestaja"].Scale = 2;

                komandaUgovor.Parameters.Add("@UkupnoDodatneUsluge", SqlDbType.Decimal).Value =
                    ugovor.UkupnoDodatneUsluge;
                komandaUgovor.Parameters["@UkupnoDodatneUsluge"].Precision = 10;
                komandaUgovor.Parameters["@UkupnoDodatneUsluge"].Scale = 2;

                komandaUgovor.Parameters.Add("@UkupanIznos", SqlDbType.Decimal).Value =
                    ugovor.UkupanIznos;
                komandaUgovor.Parameters["@UkupanIznos"].Precision = 10;
                komandaUgovor.Parameters["@UkupanIznos"].Scale = 2;

                komandaUgovor.Parameters.Add("@PopustProcenat", SqlDbType.Decimal).Value =
                    ugovor.PopustProcenat;
                komandaUgovor.Parameters["@PopustProcenat"].Precision = 5;
                komandaUgovor.Parameters["@PopustProcenat"].Scale = 2;

                komandaUgovor.Parameters.Add("@IznosPopusta", SqlDbType.Decimal).Value =
                    ugovor.IznosPopusta;
                komandaUgovor.Parameters["@IznosPopusta"].Precision = 10;
                komandaUgovor.Parameters["@IznosPopusta"].Scale = 2;

                komandaUgovor.Parameters.Add("@IznosZaPlacanje", SqlDbType.Decimal).Value =
                    ugovor.IznosZaPlacanje;
                komandaUgovor.Parameters["@IznosZaPlacanje"].Precision = 10;
                komandaUgovor.Parameters["@IznosZaPlacanje"].Scale = 2;

                ugovor.UgovorID = (int)komandaUgovor.ExecuteScalar()!;

                // 4. Upisujemo sve dodatne usluge u okviru iste transakcije.
                foreach (StavkaUgovora stavka in stavke)
                {
                    string upitStavka = @"
                INSERT INTO StavkaUgovora
                    (UgovorID, UslugaID, NazivUsluge,
                     Kolicina, JedinicnaCena, IznosStavke)
                VALUES
                    (@UgovorID, @UslugaID, @NazivUsluge,
                     @Kolicina, @JedinicnaCena, @IznosStavke);";

                    using SqlCommand komandaStavka =
                        new SqlCommand(upitStavka, konekcija, transakcija);

                    komandaStavka.Parameters.Add("@UgovorID", SqlDbType.Int).Value =
                        ugovor.UgovorID;
                    komandaStavka.Parameters.Add("@UslugaID", SqlDbType.Int).Value =
                        stavka.UslugaID;
                    komandaStavka.Parameters.Add("@NazivUsluge", SqlDbType.NVarChar).Value =
                        stavka.NazivUsluge;
                    komandaStavka.Parameters.Add("@Kolicina", SqlDbType.Int).Value =
                        stavka.Kolicina;

                    komandaStavka.Parameters.Add("@JedinicnaCena", SqlDbType.Decimal).Value =
                        stavka.JedinicnaCena;
                    komandaStavka.Parameters["@JedinicnaCena"].Precision = 10;
                    komandaStavka.Parameters["@JedinicnaCena"].Scale = 2;

                    komandaStavka.Parameters.Add("@IznosStavke", SqlDbType.Decimal).Value =
                        stavka.IznosStavke;
                    komandaStavka.Parameters["@IznosStavke"].Precision = 10;
                    komandaStavka.Parameters["@IznosStavke"].Scale = 2;

                    komandaStavka.ExecuteNonQuery();
                }
            });
        }


        // ZAJEDNICKA METODA ZA PARAMETRE UGOVORA
        private void DodajParametreUgovora(
            SqlCommand komanda, Ugovor ugovor)
        {
            komanda.Parameters.AddWithValue(
                "@LjubimacID", ugovor.LjubimacID);
            komanda.Parameters.AddWithValue(
                "@TipSmestajaID", ugovor.TipSmestajaID);
            komanda.Parameters.AddWithValue(
                "@KorisnikID", ugovor.KorisnikID);
            komanda.Parameters.AddWithValue(
                "@DatumPrijema", ugovor.DatumPrijema);
            komanda.Parameters.AddWithValue(
                "@DatumPreuzimanja", ugovor.DatumPreuzimanja);
            komanda.Parameters.AddWithValue(
                "@BrojDana", ugovor.BrojDana);
            komanda.Parameters.AddWithValue(
                "@CenaPoDanu", ugovor.CenaPoDanu);
            komanda.Parameters.AddWithValue(
                "@CenaSmestaja", ugovor.CenaSmestaja);
            komanda.Parameters.AddWithValue(
                "@UkupnoDodatneUsluge", ugovor.UkupnoDodatneUsluge);
            komanda.Parameters.AddWithValue(
                "@UkupanIznos", ugovor.UkupanIznos);
            komanda.Parameters.AddWithValue(
                "@PopustProcenat", ugovor.PopustProcenat);
            komanda.Parameters.AddWithValue(
                "@IznosPopusta", ugovor.IznosPopusta);
            komanda.Parameters.AddWithValue(
                "@IznosZaPlacanje", ugovor.IznosZaPlacanje);
        }

        // ZAJEDNICKA METODA ZA UNOS STAVKI UGOVORA
        private void DodajStavke(
            SqlConnection konekcija,
            SqlTransaction transakcija,
            int ugovorID,
            List<StavkaUgovora> stavke)
        {
            string upit = @"
                INSERT INTO StavkaUgovora
                (
                    UgovorID, UslugaID, NazivUsluge,
                    Kolicina, JedinicnaCena, IznosStavke
                )
                VALUES
                (
                    @UgovorID, @UslugaID, @NazivUsluge,
                    @Kolicina, @JedinicnaCena, @IznosStavke
                )";

            foreach (StavkaUgovora stavka in stavke)
            {
                using (SqlCommand komanda =
                    new SqlCommand(upit, konekcija, transakcija))
                {
                    komanda.Parameters.AddWithValue("@UgovorID", ugovorID);
                    komanda.Parameters.AddWithValue(
                        "@UslugaID", stavka.UslugaID);
                    komanda.Parameters.AddWithValue(
                        "@NazivUsluge", stavka.NazivUsluge);
                    komanda.Parameters.AddWithValue(
                        "@Kolicina", stavka.Kolicina);
                    komanda.Parameters.AddWithValue(
                        "@JedinicnaCena", stavka.JedinicnaCena);
                    komanda.Parameters.AddWithValue(
                        "@IznosStavke", stavka.IznosStavke);

                    komanda.ExecuteNonQuery();
                }
            }
        }
    }
}
