using Sim3.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace Sim3.Models
{
    public class Crypto : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters long")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1000, ErrorMessage = "Description cannot be longer than 1000 characters")]
        [MinLength(10, ErrorMessage = "Description must be at least 10 characters long")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [StringLength(18, ErrorMessage = "Price cannot be longer than 18 characters")]
        [MinLength(1, ErrorMessage = "Price must be at least 1 character long")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Category is required")]
        [StringLength(100, ErrorMessage = "Category cannot be longer than 100 characters")]
        [MinLength(2, ErrorMessage = "Category must be at least 2 characters long")]
        public Category Category { get; set; }
        [Required(ErrorMessage = "Image URL is required")]
        [StringLength(200, ErrorMessage = "Image URL cannot be longer than 200 characters")]
        [MinLength(5, ErrorMessage = "Image URL must be at least 5 characters long")]
        public string ImageUrl { get; set; }


    }
}
