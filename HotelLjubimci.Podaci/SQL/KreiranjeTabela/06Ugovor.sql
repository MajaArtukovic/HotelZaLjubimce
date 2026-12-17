
USE HotelLjubimciDB;
GO

CREATE TABLE Ugovor
(
    UgovorID INT IDENTITY(1,1) PRIMARY KEY,

    LjubimacID INT NOT NULL,
    TipSmestajaID INT NOT NULL,
    KorisnikID INT NOT NULL,

    DatumPrijema DATE NOT NULL,
    DatumPreuzimanja DATE NOT NULL,
    BrojDana INT NOT NULL,

    CenaPoDanu DECIMAL(10,2) NOT NULL,
    CenaSmestaja DECIMAL(10,2) NOT NULL,
    UkupnoDodatneUsluge DECIMAL(10,2) NOT NULL,
    UkupanIznos DECIMAL(10,2) NOT NULL,

    PopustProcenat DECIMAL(5,2) NOT NULL,
    IznosPopusta DECIMAL(10,2) NOT NULL,
    IznosZaPlacanje DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_Ugovor_Ljubimac
        FOREIGN KEY (LjubimacID)
        REFERENCES dbo.Ljubimac(LjubimacID),

    CONSTRAINT FK_Ugovor_TipSmestaja
        FOREIGN KEY (TipSmestajaID)
        REFERENCES dbo.TipSmestaja(TipSmestajaID),

    CONSTRAINT FK_Ugovor_Korisnik
        FOREIGN KEY (KorisnikID)
        REFERENCES dbo.Korisnik(KorisnikID),

    CONSTRAINT CK_Ugovor_Datumi
        CHECK (DatumPreuzimanja > DatumPrijema),

    CONSTRAINT CK_Ugovor_BrojDana
        CHECK (BrojDana > 0),

    CONSTRAINT CK_Ugovor_Cene
        CHECK (
            CenaPoDanu >= 0
            AND CenaSmestaja >= 0
            AND UkupnoDodatneUsluge >= 0
            AND UkupanIznos >= 0
            AND IznosPopusta >= 0
            AND IznosZaPlacanje >= 0
        ),

    CONSTRAINT CK_Ugovor_Popust
        CHECK (PopustProcenat BETWEEN 0 AND 100)
);
GO
