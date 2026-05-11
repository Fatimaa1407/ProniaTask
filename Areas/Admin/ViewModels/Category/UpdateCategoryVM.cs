using System.ComponentModel.DataAnnotations;

namespace ProniaTask.Areas.Admin.ViewModels.Category
{
    public class UpdateCategoryVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
