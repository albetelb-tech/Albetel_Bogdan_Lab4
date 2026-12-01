using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Books;

public class EditModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    [BindProperty]
    public Book Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Book.FindAsync(id);
        if (item is null) return NotFound();
        Item = item;
        await LoadOptionsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await ValidateOptionsAsync();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }
        var item = await db.Book.FindAsync(id);
        if (item is null) return NotFound();
        item.Title = Item.Title;
        item.Price = Item.Price;
        item.PublishingDate = Item.PublishingDate;
        item.AuthorID = Item.AuthorID;
        item.PublisherID = Item.PublisherID;
        await db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }

    private async Task LoadOptionsAsync()
    {
        ViewData["AuthorID"] = new SelectList(await db.Author.OrderBy(x => x.LastName).ToListAsync(), "ID", "FullName");
        ViewData["PublisherID"] = new SelectList(await db.Publisher.OrderBy(x => x.PublisherName).ToListAsync(), "ID", "PublisherName");
    }

    private async Task ValidateOptionsAsync()
    {
        if (Item.AuthorID is int authorId && !await db.Author.AnyAsync(x => x.ID == authorId))
            ModelState.AddModelError("Item.AuthorID", "Select an existing author.");
        if (Item.PublisherID is int publisherId && !await db.Publisher.AnyAsync(x => x.ID == publisherId))
            ModelState.AddModelError("Item.PublisherID", "Select an existing publisher.");
    }
}
