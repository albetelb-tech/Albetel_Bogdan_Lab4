using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Publishers;

public class DetailsModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    public Publisher Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Publisher.AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item is null) return NotFound();
        Item = item;
        return Page();
    }
}
