
USE HotelLjubimciDB;
GO

INSERT INTO Ljubimac
    (VlasnikID, Ime, Vrsta, Rasa, Pol, StarostUMesecima, Napomena)
VALUES
(
    (SELECT VlasnikID FROM Vlasnik
     WHERE Email = N'ana.petrovic@example.com'),
    N'Maks', N'Pas', N'Zlatni retriver',
    N'Mužjak', 36, N'Druželjubiv i voli šetnje.'
),
(
    (SELECT VlasnikID FROM Vlasnik
     WHERE Email = N'ana.petrovic@example.com'),
    N'Luna', N'Mačka', N'Britanska kratkodlaka',
    N'Ženka', 24, N'Mirna i naviknuta na boravak u zatvorenom.'
),
(
    (SELECT VlasnikID FROM Vlasnik
     WHERE Email = N'marko.jovanovic@example.com'),
    N'Boni', N'Pas', N'Francuski buldog',
    N'Mužjak', 18, N'Potrebna mu je redovna pažnja.'
),
(
    (SELECT VlasnikID FROM Vlasnik
     WHERE Email = N'jelena.nikolic@example.com'),
    N'Kiki', N'Papagaj', N'Tigrica',
    N'Ženka', 12, N'Naviknuta na ljude.');
GO

SELECT * FROM Ljubimac;
GO
