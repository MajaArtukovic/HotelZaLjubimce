
IF DB_ID(N'HotelLjubimciDB') IS NULL
BEGIN
    CREATE DATABASE HotelLjubimciDB;
END;
GO

USE HotelLjubimciDB;
GO

SELECT DB_NAME() AS NazivBaze;
GO
