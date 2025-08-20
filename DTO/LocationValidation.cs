using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class LocationValidation
    {
        [Required(ErrorMessage ="Location name required")]
        public string Title { get; set; }

        //[Required(ErrorMessage = "Area required")]
        //public long Area_Id { get; set; }
    }

    [MetadataType(typeof(LocationValidation))]
    public partial class Location
    {

    }
}
