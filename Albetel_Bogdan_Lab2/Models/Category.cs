using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Albetel_Bogdan_Lab2.Models;

public class Category
{
    public int ID { get; set; }
    [Display(Name = "Category Name"), Required, StringLength(100)]
    public string CategoryName { get; set; } = "";
    public ICollection<BookCategory> BookCategories { get; set; } = [];
}
