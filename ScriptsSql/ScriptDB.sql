USE master
GO


CREATE DATABASE country_db
go

USE country_db
GO


CREATE TABLE Pais
(
Id					INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
Nombre				VARCHAR(50)
)
GO

CREATE TABLE Provincia
(
Id					INT  IDENTITY(1,1) NOT NULL PRIMARY KEY,
PaisId				INT,
Nombre				VARCHAR(150)
)
GO

CREATE TABLE Distrito
(
Id					INT  IDENTITY(1,1) NOT NULL PRIMARY KEY,
ProvinciaId			INT,
Nombre				VARCHAR(200)
)


SELECT * FROM Pais
SELECT * FROM Provincia
SELECT * FROM Distrito


