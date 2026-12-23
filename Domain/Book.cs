using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

[Table("DA-Books")]
public class Book
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MinLength(5)]
    [MaxLength(100)]
    public string Title { get; set; }

    public int AuthorId { get; set;  }

    // Propriété de navigation (héritage en composition)
    [ForeignKey(nameof(AuthorId))]
    public Author Author { get; set; }

    [Column("BK_Price", TypeName = "DECIMAL(15, 3)")]
    public decimal Price { get; set; }

    public ICollection<Category> Categories { get; set; } = new List<Category>();

}
