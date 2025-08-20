using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public class CountryValidation
    {
        [Required(ErrorMessage ="Country name required")]
        public string Title { get; set; }
    }

    [MetadataType(typeof(CountryValidation))]
    public partial class Country
    {

    }
}
