using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Albetel_Bogdan_Lab2.Models;

public class Publisher
{
    public int ID { get; set; }
    [Display(Name = "Publisher Name"), Required, StringLength(150)]
    public string PublisherName { get; set; } = "";
    public ICollection<Book> Books { get; set; } = [];
}
