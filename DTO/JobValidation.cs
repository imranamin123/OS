using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace DTO
{
    public class JobValidation
    {
        [Required(ErrorMessage ="Job title required")]
        public string Title { get; set; }

        [AllowHtml]
        [Required (ErrorMessage =" Job description required")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Posting Location required")]
        public string PostingLocation { get; set; }

        [Required(ErrorMessage = "ContactNo required")]
        public string ContactNo { get; set; }

        //[Required]
        //public Nullable<short> TotalPositions { get; set; }
        //[Required]
        //public Nullable<short> EducationType_Id { get; set; }
        //[Required]
        //public Nullable<short> JobShifType_Id { get; set; }
        //[Required]
        //public Nullable<short> JobType_Id { get; set; }
        //[Required]
        //public Nullable<short> JobCategory_Id { get; set; }
        //[Required]
        //public Nullable<short> Gender_Id { get; set; }
        //[Required]
        //public Nullable<short> JobCareerLevelType_Id { get; set; }

        [Required(ErrorMessage ="Posting date required")]
        public Nullable<System.DateTime> PostingDate { get; set; }
        
        //[Required(ErrorMessage = "Apply Before date required")]
        //public Nullable<System.DateTime> ApplyBefore { get; set; }
        //[Required(ErrorMessage ="Job status required")]
        //public Nullable<short> StatusType_Id { get; set; }

    }

    [MetadataType(typeof(JobValidation))]
    public partial class Job
    {
        private OSDBContext db;

        public Job()
        {
            db = new OSDBContext();
        }
        public IEnumerable<EducationType> EducationTypeList
        {
            get
            {
                return db.EducationTypes.ToList();
            }
        }

        public IEnumerable<Gender> GenderList
        {
            get
            {
                return db.Genders.ToList();
            }
        }
        public IEnumerable<JobCareerLevelType> JobCareerLevelTypeList
        {
            get
            {
                return db.JobCareerLevelTypes.ToList();
            }
        }
        public IEnumerable<JobCategoryType> JobCategoryTypList
        {
            get
            {
                return db.JobCategoryTypes.ToList();
            }
        }
        public IEnumerable<JobShiftType> JobShiftTypeList
        {
            get
            {
                return db.JobShiftTypes.ToList();
            }
        }
        public IEnumerable<JobType> JobTypeList
        {
            get
            {
                return db.JobTypes.ToList();
            }
        }
        public IEnumerable<StatusType> StatusTypeList
        {
            get
            {
                return db.StatusTypes.ToList();
            }
        }

    }
}

