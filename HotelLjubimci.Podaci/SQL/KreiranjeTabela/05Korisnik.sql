
USE HotelLjubimciDB;
GO

CREATE TABLE Korisnik
(
    KorisnikID INT IDENTITY(1,1) PRIMARY KEY,
    Ime NVARCHAR(50) NOT NULL,
    Prezime NVARCHAR(50) NOT NULL,
    KorisnickoIme NVARCHAR(50) NOT NULL,
    Lozinka NVARCHAR(255) NOT NULL,
    Uloga NVARCHAR(30) NOT NULL,

    CONSTRAINT UQ_Korisnik_KorisnickoIme
        UNIQUE (KorisnickoIme),

    CONSTRAINT CK_Korisnik_Uloga
        CHECK (Uloga IN (N'Administrator', N'Zaposleni'))
);
GO
