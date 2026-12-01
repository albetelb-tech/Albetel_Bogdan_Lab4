using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Categories;

public class IndexModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    public List<Category> Items { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Items = await db.Category.AsNoTracking().OrderBy(x => x.CategoryName).ToListAsync();
    }
}
