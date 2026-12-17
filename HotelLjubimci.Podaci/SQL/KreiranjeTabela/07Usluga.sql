USE HotelLjubimciDB;
GO

CREATE TABLE Usluga
(
    UslugaID INT IDENTITY(1,1) PRIMARY KEY,
    Naziv NVARCHAR(100) NOT NULL,
    Opis NVARCHAR(250),
    Cena DECIMAL(10,2) NOT NULL,

    CONSTRAINT CK_Usluga_Cena
        CHECK (Cena >= 0),

    CONSTRAINT UQ_Usluga_Naziv
        UNIQUE (Naziv)
);
GO
