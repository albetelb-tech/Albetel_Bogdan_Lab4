using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Books;

public class IndexModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    public List<Book> Items { get; private set; } = [];
    public SelectList Authors { get; private set; } = null!;
    public int? AuthorId { get; private set; }

    public async Task OnGetAsync(int? authorId)
    {
        AuthorId = authorId;
        Authors = new SelectList(await db.Author.OrderBy(x => x.LastName).ToListAsync(), "ID", "FullName", authorId);
        var books = db.Book.AsNoTracking().Include(x => x.Author).Include(x => x.Publisher)
            .Include(x => x.BookCategories).ThenInclude(link => link.Category).AsQueryable();
        if (authorId.HasValue)
            books = books.Where(x => x.AuthorID == authorId);
        Items = await books.OrderBy(x => x.Title).ThenBy(x => x.ID).ToListAsync();
    }
}
