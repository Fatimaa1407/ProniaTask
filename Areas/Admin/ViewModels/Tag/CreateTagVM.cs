using System.ComponentModel.DataAnnotations;

namespace ProniaTask.Areas.Admin.ViewModels.Tag
{
    public class CreateTagVM
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        public int ProductId { get; set; }
    }
}
