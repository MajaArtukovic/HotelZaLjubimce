
USE HotelLjubimciDB;
GO

-- Procedura za ucitavanje svih ugovora
CREATE OR ALTER PROCEDURE dbo.UcitajSveUgovore
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UgovorID,
        LjubimacID,
        TipSmestajaID,
        KorisnikID,
        DatumPrijema,
        DatumPreuzimanja,
        BrojDana,
        CenaPoDanu,
        CenaSmestaja,
        UkupnoDodatneUsluge,
        UkupanIznos,
        PopustProcenat,
        IznosPopusta,
        IznosZaPlacanje
    FROM dbo.Ugovor
    ORDER BY DatumPrijema DESC;
END;
GO

-- Procedura za ucitavanje ugovora prema ID-ju
CREATE OR ALTER PROCEDURE dbo.UcitajUgovorPoID
    @UgovorID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        UgovorID,
        LjubimacID,
        TipSmestajaID,
        KorisnikID,
        DatumPrijema,
        DatumPreuzimanja,
        BrojDana,
        CenaPoDanu,
        CenaSmestaja,
        UkupnoDodatneUsluge,
        UkupanIznos,
        PopustProcenat,
        IznosPopusta,
        IznosZaPlacanje
    FROM dbo.Ugovor
    WHERE UgovorID = @UgovorID;
END;
GO
