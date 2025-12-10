USE HOUR_Zadanie
GO

IF EXISTS (SELECT 1 FROM sys.procedures with(nolock) WHERE object_id = object_id('dbo.TravelOrderUpdate'))
	DROP PROCEDURE dbo.TravelOrderUpdate
GO

CREATE PROCEDURE dbo.TravelOrderUpdate
(
	@id INT,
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
	@Status VARCHAR(10)
)
AS
BEGIN

	UPDATE dbo.TravelOrder 
		SET EmployeeId = @EmployeeId,
			StartCityId = @StartCityId,
			EndCityId = @EndCityId,
			[Started] = @Started,
			Ended = @Ended,
			Car = @Car,
			Bus = @Bus,
			PublicTransport = @PublicTransport,
			OnFoot = @OnFoot,
			Train = @Train,
			Taxi = @Taxi,
			Airplane = @Airplane,
			Status = @Status
	WHERE Id = @id

	SELECT @@ROWCOUNT

END