USE HOUR_Zadanie
GO

IF EXISTS (SELECT 1 FROM sys.procedures with(nolock) WHERE object_id = object_id('dbo.TravelOrderGet'))
	DROP PROCEDURE dbo.TravelOrderGet
GO

CREATE PROCEDURE dbo.TravelOrderGet 
(
	@id INT = NULL
)
AS
BEGIN

	SELECT travel.*,
		startCity.[Country] AS StartCityCountry, startCity.Name AS StartCityName, startCity.Location.Lat AS StartCityLatitude,startCity.Location.Long AS StartCityLongitude,
		endCity.[Country] AS EndCityCountry, endCity.Name AS EndCityName, endCity.Location.Lat AS EndCityLatitude,endCity.Location.Long AS EndCityLongitude,
		e.PersonalNumber, e.FirstName, e.Surname, e.BirthDatum, e.BirthNumber
	FROM dbo.TravelOrder travel
	JOIN dbo.City startCity WITH(NOLOCK) ON travel.StartCityId = startCity.Id 
	JOIN dbo.City endCity WITH(NOLOCK) ON travel.EndCityId = endCity.Id
	JOIN dbo.Employee e WITH(NOLOCK) ON travel.EmployeeId = e.Id
	WHERE travel.Id = (CASE WHEN @id IS NULL THEN travel.Id ELSE @Id END)

END
