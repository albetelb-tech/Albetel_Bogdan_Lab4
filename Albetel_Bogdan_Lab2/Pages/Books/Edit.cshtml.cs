using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Books;

public class EditModel(Albetel_Bogdan_Lab2Context db) : BookCategoriesPageModel(db)
{
    [BindProperty]
    public Book Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await Db.Book.Include(x => x.BookCategories).FirstOrDefaultAsync(x => x.ID == id);
        if (item is null) return NotFound();
        Item = item;
        await LoadCategoriesAsync(item.BookCategories.Select(link => link.CategoryID));
        await LoadOptionsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        await ValidateOptionsAsync();
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            await LoadCategoriesAsync(SelectedCategories);
            return Page();
        }
        var item = await Db.Book.Include(x => x.BookCategories).FirstOrDefaultAsync(x => x.ID == id);
        if (item is null) return NotFound();
        item.Title = Item.Title;
        item.Price = Item.Price;
        item.PublishingDate = Item.PublishingDate;
        item.AuthorID = Item.AuthorID;
        item.PublisherID = Item.PublisherID;
        await UpdateBookCategoriesAsync(item);
        await Db.SaveChangesAsync();
        return RedirectToPage("./Index");
    }

    private async Task LoadOptionsAsync()
    {
        ViewData["AuthorID"] = new SelectList(await Db.Author.OrderBy(x => x.LastName).ToListAsync(), "ID", "FullName");
        ViewData["PublisherID"] = new SelectList(await Db.Publisher.OrderBy(x => x.PublisherName).ToListAsync(), "ID", "PublisherName");
    }

    private async Task ValidateOptionsAsync()
    {
        if (Item.AuthorID is int authorId && !await Db.Author.AnyAsync(x => x.ID == authorId))
            ModelState.AddModelError("Item.AuthorID", "Select an existing author.");
        if (Item.PublisherID is int publisherId && !await Db.Publisher.AnyAsync(x => x.ID == publisherId))
            ModelState.AddModelError("Item.PublisherID", "Select an existing publisher.");
    }
}
