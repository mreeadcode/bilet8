using bilet8.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace bilet8.Models
{
    public class Project : BaseEntity
    {
        [Required(ErrorMessage ="Ad mutleq daxil olunmalidir.")]
        [StringLength(20, ErrorMessage = "Name cannot be longer than 10 characters.", MinimumLength = 3)]
        public string Name { get; set; }
        [Required(ErrorMessage = "Category mutleq daxil olunmalidir.")]
        [StringLength(20, ErrorMessage = "Name cannot be longer than 10 characters.", MinimumLength = 3)]
        public Category Category { get; set; }
        public int CategoryId { get; set; }
        [Required(ErrorMessage = "Shekil mutleq daxil olunmalidir.")]
        public string Image {  get; set; }
    }
}
