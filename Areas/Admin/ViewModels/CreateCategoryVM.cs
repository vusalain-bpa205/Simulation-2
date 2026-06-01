using System.ComponentModel.DataAnnotations;

namespace Sim3.Areas.Admin.ViewModels
{
    public record CreateCategoryVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string Name { get; set; }
    }
}
