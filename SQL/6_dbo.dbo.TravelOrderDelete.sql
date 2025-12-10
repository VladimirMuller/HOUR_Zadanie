USE HOUR_Zadanie
GO

IF EXISTS (SELECT 1 FROM sys.procedures with(nolock) WHERE object_id = object_id('dbo.TravelOrderDelete'))
	DROP PROCEDURE dbo.TravelOrderDelete
GO

CREATE PROCEDURE dbo.TravelOrderDelete 
(
	@id INT
)
AS
BEGIN

	DELETE FROM dbo.TravelOrder WHERE Id = @id

END