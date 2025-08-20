using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class AreaValidation
    {
        [Required(ErrorMessage ="Area name required")]
        public string Title { get; set; }

        [Required(ErrorMessage = "City required")]
        public long City_Id { get; set; }
    }

    [MetadataType(typeof(AreaValidation))]
    public partial class Area
    {

    }
}
