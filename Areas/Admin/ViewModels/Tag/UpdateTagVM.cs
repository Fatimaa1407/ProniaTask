using System.ComponentModel.DataAnnotations;

namespace ProniaTask.Areas.Admin.ViewModels.Tag
{
    public class UpdateTagVM
    {
        [Required(ErrorMessage="Name is required")]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
