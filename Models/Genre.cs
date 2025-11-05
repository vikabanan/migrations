using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
    }
}
