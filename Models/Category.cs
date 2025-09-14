using System.ComponentModel.DataAnnotations;

namespace MyProject.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [StringLength(100)]
       
        public string Name { get; set; }

        [Required(ErrorMessage = "Category Description is required")]

        [StringLength(500)]
        public string Description { get; set; }

        public ICollection<Product>? Products { get; set; }


    }
}
