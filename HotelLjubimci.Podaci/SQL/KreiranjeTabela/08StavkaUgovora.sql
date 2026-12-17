
USE HotelLjubimciDB;
GO

CREATE TABLE StavkaUgovora
(
    StavkaUgovoraID INT IDENTITY(1,1) PRIMARY KEY,

    UgovorID INT NOT NULL,
    UslugaID INT NOT NULL,

    NazivUsluge NVARCHAR(100) NOT NULL,
    Kolicina INT NOT NULL,
    JedinicnaCena DECIMAL(10,2) NOT NULL,
    IznosStavke DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_StavkaUgovora_Ugovor
        FOREIGN KEY (UgovorID)
        REFERENCES dbo.Ugovor(UgovorID),

    CONSTRAINT FK_StavkaUgovora_Usluga
        FOREIGN KEY (UslugaID)
        REFERENCES dbo.Usluga(UslugaID),

    CONSTRAINT CK_StavkaUgovora_Kolicina
        CHECK (Kolicina > 0),

    CONSTRAINT CK_StavkaUgovora_Cene
        CHECK (JedinicnaCena >= 0 AND IznosStavke >= 0)
);
GO
