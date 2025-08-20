IF EXISTS (SELECT * FROM sysObjects o WHERE o.name = 'spCommonSchoolSearchList')
	DROP PROC spCommonSchoolSearchList
go

-- ==========================================================================================
-- Created By:	Imran Amin
-- Create date: 21-Jun-2025
-- Description:	
-- ==========================================================================================

CREATE procedure spCommonSchoolSearchList
	@Country_Id int,
	@City_Id int = NULL,
	@Area_Id int = NULL,
	@Location_Id int = NULL,
	@SchoolType_Id int = NULL,
	@SchoolName	varchar(500) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	select @SchoolName


	SELECT Id
		,SchoolName
		,PhoneNo
		,Email
		,Website
		,Address
		,GenderType_Id
		,HeadBranch_Id
		,Comments
		,RegistrationDate
		,SchoolType_Id
		,Country_Id
		,City_Id
		,Area_Id
		,Location_Id
		,user_Id
		,StatusType_Id
	FROM School
	WHERE
		Country_Id = @Country_Id AND 
		(City_Id = @City_Id OR @City_Id IS NULL) AND
		(Area_Id = @Area_Id OR @Area_Id IS NULL) AND
		(Location_Id = @Location_Id OR @Location_Id IS NULL) AND
		(SchoolType_Id = @SchoolType_Id OR @SchoolType_Id IS NULL) AND
		(SchoolName like '%' + @SchoolName + '%' OR @SchoolName = '' OR @SchoolName IS NULL)
		
END
GO

exec spCommonSchoolSearchList 12,null,null,null,null, null

