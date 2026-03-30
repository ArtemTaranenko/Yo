using Microsoft.EntityFrameworkCore;

namespace Prep.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; }
        [Precision (18,4)]
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public virtual Category? Category { get; set; }
        public virtual ICollection<Tag>? Tags { get; set; }

    }
}
