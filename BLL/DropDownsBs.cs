using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BLL
{
    public class DropDownsBs
    {
        public IEnumerable<EducationType> EducationTypeList
        {
            get
            {
                return new EducationTypeDb().GetAll();
            }
        }

        public IEnumerable<Gender> GenderList
        {
            get
            {
                return new GenderDb().GetAll();
            }
        }
        public IEnumerable<JobCareerLevelType> JobCareerLevelTypeList
        {
            get
            {
                return new JobCareerLevelTypeDb().GetAll();
            }
        }
        public IEnumerable<JobCategoryType> JobCategoryTypList
        {
            get
            {
                return new JobCategoryTypDb().GetAll();
            }
        }
        public IEnumerable<JobShiftType> JobShiftTypeList
        {
            get
            {
                return new JobShiftTypeDb().GetAll();
            }
        }
        public IEnumerable<JobType> JobTypeList
        {
            get
            {
                return new JobTypeDb().GetAll();
            }
        }

    }
}
