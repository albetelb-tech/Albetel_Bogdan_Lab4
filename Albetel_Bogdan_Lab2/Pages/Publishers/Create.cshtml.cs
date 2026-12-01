using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Publishers;

public class CreateModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    [BindProperty]
    public Publisher Item { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {

        if (!ModelState.IsValid)
        {

            return Page();
        }
        var item = new Publisher
        {
            PublisherName = Item.PublisherName,
        };
        db.Publisher.Add(item);
        await db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
