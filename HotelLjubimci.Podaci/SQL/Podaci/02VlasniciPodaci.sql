
USE HotelLjubimciDB;
GO

INSERT INTO Vlasnik (Ime, Prezime, Telefon, Email, Adresa)
VALUES
(N'Ana', N'Petrović', N'0641234567',
 N'ana.petrovic@example.com', N'Zrenjanin'),

(N'Marko', N'Jovanović', N'0639876543',
 N'marko.jovanovic@example.com', N'Novi Sad'),

(N'Jelena', N'Nikolić', N'0654567890',
 N'jelena.nikolic@example.com', N'Beograd');
GO

SELECT * FROM Vlasnik;
GO
