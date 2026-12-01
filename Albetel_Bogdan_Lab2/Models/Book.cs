using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Albetel_Bogdan_Lab2.Models;

public class Book
{
    public int ID { get; set; }
    [Display(Name = "Book Title"), Required, StringLength(200)]
    public string Title { get; set; } = "";
    [Column(TypeName = "decimal(6, 2)"), Range(0, 9999.99)]
    public decimal Price { get; set; }
    [Display(Name = "Publishing Date"), DataType(DataType.Date)]
    public DateTime PublishingDate { get; set; }
    [Display(Name = "Publisher")]
    public int? PublisherID { get; set; }
    public Publisher? Publisher { get; set; }
    [Display(Name = "Author")]
    public int? AuthorID { get; set; }
    public Author? Author { get; set; }
    public ICollection<BookCategory> BookCategories { get; set; } = [];
}
