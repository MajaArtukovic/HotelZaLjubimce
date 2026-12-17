
USE HotelLjubimciDB;
GO

CREATE TABLE TipSmestaja
(
    TipSmestajaID INT IDENTITY(1,1) PRIMARY KEY,
    Naziv NVARCHAR(50) NOT NULL,
    Opis NVARCHAR(200),
    CenaPoDanu DECIMAL(10,2) NOT NULL,

    CONSTRAINT CK_TipSmestaja_Cena
        CHECK (CenaPoDanu >= 0),

    CONSTRAINT UQ_TipSmestaja_Naziv
        UNIQUE (Naziv)
);
GO
