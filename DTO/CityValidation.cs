using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class CityValidation
    {
        [Required(ErrorMessage ="City name required")]
        public string Title { get; set; }

        [Required(ErrorMessage ="Country required")]
        public long Country_Id { get; set; }
    }

    [MetadataType(typeof(CityValidation))]
    public partial class City
    {
    }
}
