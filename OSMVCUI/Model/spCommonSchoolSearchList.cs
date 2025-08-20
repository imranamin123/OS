using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OSMVCUI.Model
{
    public class spCommonSchoolSearchList
    {
        public int Id { get; set; }
        public string SchoolName { get; set; }
        public string PhoneNo { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string Address { get; set; }
        public int GenderType_Id { get; set; }
        public int HeadBranch_Id { get; set; }
        public string Comments { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int SchoolType_Id { get; set; }
        public int Country_Id { get; set; }
        public int City_Id { get; set; }
        public int Area_Id { get; set; }
        public int Location_Id { get; set; }
        public int user_Id { get; set; }
        public int StatusType_Id { get; set; }
    }
}