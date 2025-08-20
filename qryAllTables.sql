
BEGIN TRANSACTION [Tran1]
	BEGIN TRY
			print 'usergrouptype'
			select * from usergrouptype
			print 'users'
			select * from users
			print 'CurriculaType'
			select * from CurriculaType
			print 'School_CurriculaType'
			select * from School_CurriculaType
			print 'SchoolType'
			select * from SchoolType
			print 'School_SchoolType'
			select * from School_SchoolType
			print 'Job'
			select * from Job
			print 'School'
			select * from School
			print 'JobCategoryType'
			select * from JobCategoryType
			print 'EducationType'
			select * from EducationType
			print 'StatusType'
			select * from StatusType
			print 'JobCareerLevelType'
			select * from JobCareerLevelType
			print 'JobShiftType'
			select * from JobShiftType
			print 'JobType'
			select * from JobType
			print 'Gender'
			select * from Gender
			print 'Location'
			select * from Location
			print 'Area'
			select * from Area
			print 'City'
			select * from City
			print 'Country'
			select * from Country
			print 'GenderType'
			select * from GenderType

		COMMIT TRANSACTION [Tran1]
		print 'transaction successful'


	END TRY

BEGIN CATCH
	ROLLBACK TRANSACTION [Tran1]
	print 'transaction rollbacked'
END CATCH  


