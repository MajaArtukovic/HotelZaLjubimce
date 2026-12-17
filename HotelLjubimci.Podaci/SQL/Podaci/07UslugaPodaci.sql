
USE HotelLjubimciDB;
GO

INSERT INTO Usluga (Naziv, Opis, Cena)
VALUES
(N'Šetnja', N'Dodatna šetnja ljubimca', 500),
(N'Kupanje', N'Kupanje i osnovno sušenje ljubimca', 1000),
(N'Nega i četkanje', N'Nega dlake i četkanje ljubimca', 700),
(N'Dodatna igra i aktivnost', N'Dodatno vreme za igru i aktivnosti', 400);
GO

SELECT * FROM Usluga;
