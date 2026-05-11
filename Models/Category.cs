using System.ComponentModel.DataAnnotations;

namespace ProniaTask.Models
{
    public class Category : BaseEntity
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
