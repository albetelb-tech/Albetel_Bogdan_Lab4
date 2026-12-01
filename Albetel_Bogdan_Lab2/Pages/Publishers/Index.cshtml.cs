using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models.ViewModels;

namespace Albetel_Bogdan_Lab2.Pages.Publishers;

public class IndexModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    public PublisherIndexData Data { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var items = await db.Publisher.AsNoTracking()
            .OrderBy(x => x.PublisherName).ThenBy(x => x.ID).ToListAsync();
        var selected = id.HasValue
            ? await db.Publisher.AsNoTracking().Include(x => x.Books).ThenInclude(book => book.Author).FirstOrDefaultAsync(x => x.ID == id)
            : null;
        if (id.HasValue && selected is null)
            return NotFound();

        Data = new PublisherIndexData
        {
            Publishers = items,
            Selected = selected,
            Books = selected?.Books.OrderBy(book => book.Title).ThenBy(book => book.ID).ToList() ?? []
        };
        return Page();
    }
}
