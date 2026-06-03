using bilet8.Models.Base;

namespace bilet8.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }
        public List<Project> Projects { get; set; } = [];
    }
}
