USE HOUR_Zadanie
GO

IF EXISTS (SELECT 1 FROM sys.procedures with(nolock) WHERE object_id = object_id('dbo.TravelOrderCreate'))
	DROP PROCEDURE dbo.TravelOrderCreate
GO

CREATE PROCEDURE dbo.TravelOrderCreate
(
	@EmployeeId INT,
	@StartCityId INT,
	@EndCityId INT,
	@Started  DATETIME,
	@Ended DATETIME,
	@Car BIT,
	@Bus BIT,
	@PublicTransport BIT,
	@OnFoot BIT,
	@Train BIT,
	@Taxi BIT,
	@Airplane BIT,
	@Status VARCHAR(10) = 'Vytvorený'
)
AS
BEGIN

	INSERT INTO dbo.TravelOrder (Created, EmployeeId,StartCityId,EndCityId,[Started],Ended,	Car,Bus,PublicTransport,OnFoot,Train,Taxi,Airplane,[Status])
		SELECT GETDATE(), @EmployeeId,@StartCityId,@EndCityId,@Started,@Ended,@Car,@Bus,@PublicTransport,@OnFoot,@Train,@Taxi,@Airplane,@Status

	SELECT @@ROWCOUNT		

END