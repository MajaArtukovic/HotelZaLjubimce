
USE HotelLjubimciDB;
GO

CREATE TABLE Ljubimac
(
    LjubimacID INT IDENTITY(1,1) PRIMARY KEY,
    VlasnikID INT NOT NULL,
    Ime NVARCHAR(50) NOT NULL,
    Vrsta NVARCHAR(50) NOT NULL,
    Rasa NVARCHAR(50),
    Pol NVARCHAR(15),
    StarostUMesecima INT,
    Napomena NVARCHAR(300),

    CONSTRAINT FK_Ljubimac_Vlasnik
        FOREIGN KEY (VlasnikID)
        REFERENCES dbo.Vlasnik(VlasnikID),

    CONSTRAINT CK_Ljubimac_Starost
        CHECK (
            StarostUMesecima IS NULL OR StarostUMesecima BETWEEN 0 AND 600
             )
);
GO
