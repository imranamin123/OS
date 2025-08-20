using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class UserValidation
    {
        [Required(ErrorMessage ="username is required")]
        public string username { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string password { get; set; }

        //[Required(ErrorMessage = "New password is required")]
        //public string NewPassword { get; set; }

        [Required(ErrorMessage = "Confirm password is required")]
        public string ConfirmPassword { get; set; }


    }

    [MetadataType(typeof(UserValidation))]
    public partial class User
    {
        //public string ConfirmPassword { get; set; }

        public long SearchSchoolId { get; set; }
        public long SearchBranchId { get; set; }
        public string ConfirmPassword { get; set; }
    }

}
