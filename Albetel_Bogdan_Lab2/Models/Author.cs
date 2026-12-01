using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Albetel_Bogdan_Lab2.Models;

public class Author
{
    public int ID { get; set; }
    [Display(Name = "First Name"), Required, StringLength(100)]
    public string FirstName { get; set; } = "";
    [Display(Name = "Last Name"), Required, StringLength(100)]
    public string LastName { get; set; } = "";
    [Display(Name = "Full Name")]
    public string FullName => $"{FirstName} {LastName}";
    public ICollection<Book> Books { get; set; } = [];
}
