using System.ComponentModel.DataAnnotations;

namespace ProniaTask.Areas.Admin.ViewModels.Category
{
    public class CreateCategoryVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public int ProductId { get; set; }
    }
}
