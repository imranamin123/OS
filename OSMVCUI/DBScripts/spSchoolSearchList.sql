IF EXISTS (SELECT * FROM sysObjects o WHERE o.name = 'spSchoolSearchList')
	DROP PROC spSchoolSearchList
go

-- ==========================================================================================
-- Created By:	Imran Amin
-- Create date: 09-Jul-2025
-- Description:	
-- ==========================================================================================

CREATE procedure [dbo].[spSchoolSearchList]
	@CompanyID int,
	@StartDate date=null,
	@EndDate date=null,
	@StartGLAccountNo varchar(50)=null,
	@EndGLAccountNo varchar(50)=null

AS
BEGIN
	SET	NOCOUNT ON;
END