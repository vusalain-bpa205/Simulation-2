using Sim3.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Sim3.Models
{
    public class Category : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters long")]
        public string Name { get; set; }
        List<Crypto> Cryptos { get; set; }
    }
}
