using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Publishers;

public class IndexModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    public List<Publisher> Items { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Items = await db.Publisher.AsNoTracking().OrderBy(x => x.PublisherName).ToListAsync();
    }
}
