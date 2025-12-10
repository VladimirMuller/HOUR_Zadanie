USE HOUR_Zadanie
GO

IF EXISTS (SELECT 1 FROM sys.tables with(nolock) WHERE object_id = object_id('dbo.City'))
	DROP TABLE dbo.City
GO

CREATE TABLE dbo.City
(
	Id             INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Name]	       NVARCHAR(100) NOT NULL,
	[Country]	   NVARCHAR(100) NOT NULL,
	[Location]     GEOGRAPHY NOT NULL
)
GO


-- 4326: degrees
-- lantitude: +North, -South
-- longitude: +East,  -West
INSERT dbo.City ([Name], [Country], [Location])
	SELECT 'Žilina'     AS [Name], 'Slovensko' AS [Country], geography::Point('49.223442', '18.739328' , 4326) AS [Location]

INSERT dbo.City ([Name], [Country], [Location])
	SELECT 'Bratislava' AS [Name], 'Slovensko' AS [Country], geography::Point('48.143889', '17.109722' , 4326) AS [Location]

INSERT dbo.City ([Name], [Country], [Location])
	SELECT 'Košice'     AS [Name], 'Slovensko' AS [Country], geography::Point('48.72',     '21.258056' , 4326) AS [Location]


SELECT [Name], [Country], [Location].Lat 'zemepisná šírka', [Location].Long 'zemepisná dĺžka' FROM dbo.City





