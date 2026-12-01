using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Categories;

public class EditModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    [BindProperty]
    public Category Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Category.FindAsync(id);
        if (item is null) return NotFound();
        Item = item;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {

        if (!ModelState.IsValid)
        {

            return Page();
        }
        var item = await db.Category.FindAsync(id);
        if (item is null) return NotFound();
        item.CategoryName = Item.CategoryName;
        await db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}
