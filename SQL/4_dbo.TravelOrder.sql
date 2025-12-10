USE HOUR_Zadanie
GO

IF EXISTS (SELECT 1 FROM sys.tables with(nolock) WHERE object_id = object_id('dbo.TravelOrder'))
	DROP TABLE dbo.TravelOrder
GO

CREATE TABLE dbo.TravelOrder
(
	Id             INT NOT NULL PRIMARY KEY IDENTITY(1,1),
	[Created]	   DATE NOT NULL,
	[EmployeeId]   INT NOT NULL,
	[StartCityId]  INT NOT NULL,
	[EndCityId]    INT NOT NULL,
	[Started]      DATETIME,
	[Ended]        DATETIME,
	[Car]		   BIT NOT NULL,
	[Bus]          BIT NOT NULL,
	[PublicTransport] BIT NOT NULL,
	[OnFoot]       BIT NOT NULL,
	[Train]        BIT NOT NULL,
	[Taxi]         BIT NOT NULL,
	[Airplane]     BIT NOT NULL,
	[Status]       VARCHAR(10) NOT NULL,

	CONSTRAINT fk_Employee FOREIGN KEY (EmployeeId) REFERENCES dbo.Employee(ID),
	CONSTRAINT fk_StartCity FOREIGN KEY (StartCityId) REFERENCES dbo.City(ID),
	CONSTRAINT fk_EndCity FOREIGN KEY (EndCityId) REFERENCES dbo.City(ID),
);

--SELECT * FROM  dbo.TravelOrder