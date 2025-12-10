USE HOUR_Zadanie
GO

IF EXISTS (SELECT 1 FROM sys.tables with(nolock) WHERE object_id = object_id('dbo.Employee'))
	DROP TABLE dbo.Employee
GO

CREATE TABLE dbo.Employee
(
	Id             INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	PersonalNumber NVARCHAR(10) NOT NULL,
	FirstName      NVARCHAR(100) NOT NULL,
	Surname        NVARCHAR(100) NOT NULL,
	BirthDatum     DATE NOT NULL,
	BirthNumber    VARCHAR(11) NULL,
	CONSTRAINT uq_PersonalNumber UNIQUE(PersonalNumber) 
)
GO

INSERT dbo.Employee (PersonalNumber,FirstName,Surname,BirthDatum,BirthNumber)
	SELECT '1234567890' AS PersonalNumber, 'Jožko' AS FirstName, 'Mrkvička' AS Surname, CONVERT(DATE, '26.03.1964', 104) AS BirthDatum, '6403260589' AS BirthNumber

INSERT dbo.Employee (PersonalNumber,FirstName,Surname,BirthDatum,BirthNumber)
	SELECT '1' AS PersonalNumber, 'Santa' AS FirstName, 'Claus' AS Surname, CONVERT(DATE, '01.01.0001', 104) AS BirthDatum, '' AS BirthNumber

INSERT dbo.Employee (PersonalNumber,FirstName,Surname,BirthDatum,BirthNumber)
	SELECT '2' AS PersonalNumber, 'Sherlock' AS FirstName, 'Holmes' AS Surname, CONVERT(DATE, '06.01.1854', 104) AS BirthDatum, '' AS BirthNumber

INSERT dbo.Employee (PersonalNumber,FirstName,Surname,BirthDatum,BirthNumber)
	SELECT '3' AS PersonalNumber, 'Harry' AS FirstName, 'Potter' AS Surname, CONVERT(DATE, '31.07.1980', 104) AS BirthDatum, '8007318451' AS BirthNumber

--SELECT * FROM dbo.Employee