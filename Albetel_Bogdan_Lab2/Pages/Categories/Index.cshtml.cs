using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models.ViewModels;

namespace Albetel_Bogdan_Lab2.Pages.Categories;

public class IndexModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    public CategoryIndexData Data { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var items = await db.Category.AsNoTracking()
            .OrderBy(x => x.CategoryName).ThenBy(x => x.ID).ToListAsync();
        var selected = id.HasValue
            ? await db.Category.AsNoTracking().Include(x => x.BookCategories).ThenInclude(link => link.Book).ThenInclude(book => book.Author).FirstOrDefaultAsync(x => x.ID == id)
            : null;
        if (id.HasValue && selected is null)
            return NotFound();

        Data = new CategoryIndexData
        {
            Categories = items,
            Selected = selected,
            Books = selected?.BookCategories.Select(link => link.Book).OrderBy(book => book.Title).ThenBy(book => book.ID).ToList() ?? []
        };
        return Page();
    }
}
