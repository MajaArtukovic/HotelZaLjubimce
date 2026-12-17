
USE HotelLjubimciDB;
GO

INSERT INTO TipSmestaja (Naziv, Opis, CenaPoDanu)
VALUES
(
    N'Pojedinačni smeštaj',
    N'Ljubimac boravi sam u zasebnom prostoru, bez drugih životinja.',
    2000
),
(
    N'Deljeni smeštaj',
    N'Ljubimac boravi u zajedničkom prostoru sa drugim životinjama.',
    1200
);
GO

SELECT * FROM TipSmestaja;
GO
