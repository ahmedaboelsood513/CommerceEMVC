using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CommerceEMVC.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        public string ?Image { get; set; } // اسم ملف الصورة في wwwroot/images
        public string ?ImageUrl { get; internal set; }

        [NotMapped] // مش هيتخزن في DB
        public IFormFile? ImageFile { get; set; }
        public decimal Quantity { get; internal set; }
    }
}
