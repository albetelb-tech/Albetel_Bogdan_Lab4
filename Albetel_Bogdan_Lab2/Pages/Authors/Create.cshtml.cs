using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Authors;

public class CreateModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    [BindProperty]
    public Author Item { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {

        if (!ModelState.IsValid)
        {

            return Page();
        }
        var item = new Author
        {
            FirstName = Item.FirstName,
            LastName = Item.LastName,
        };
        db.Author.Add(item);
        await db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
