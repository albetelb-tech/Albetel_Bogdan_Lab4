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

    public string CurrentFilter { get; private set; } = "";
    public string CurrentSort { get; private set; } = "";
    public string TitleSort => CurrentSort == "" ? "title_desc" : "";
    public string AuthorSort => CurrentSort == "author" ? "author_desc" : "author";

    public async Task OnGetAsync(int? authorId, string? sortOrder, string? searchString)
    {
        AuthorId = authorId;
        CurrentFilter = searchString?.Trim() ?? "";
        CurrentSort = sortOrder is "title_desc" or "author" or "author_desc" ? sortOrder : "";
        Authors = new SelectList(await db.Author.OrderBy(x => x.LastName).ToListAsync(), "ID", "FullName", authorId);
        var books = db.Book.AsNoTracking().Include(x => x.Author).Include(x => x.Publisher)
            .Include(x => x.BookCategories).ThenInclude(link => link.Category).AsQueryable();
        if (authorId.HasValue)
            books = books.Where(x => x.AuthorID == authorId);
        if (CurrentFilter.Length > 0)
        {
            books = books.Where(x => x.Title.Contains(CurrentFilter) ||
                (x.Author != null && (x.Author.FirstName + " " + x.Author.LastName).Contains(CurrentFilter)));
        }

        var sorted = CurrentSort switch
        {
            "title_desc" => books.OrderByDescending(x => x.Title),
            "author" => books.OrderBy(x => x.Author == null ? "" : x.Author.FirstName + " " + x.Author.LastName),
            "author_desc" => books.OrderByDescending(x => x.Author == null ? "" : x.Author.FirstName + " " + x.Author.LastName),
            _ => books.OrderBy(x => x.Title)
        };
        Items = await sorted.ThenBy(x => x.Title).ThenBy(x => x.ID).ToListAsync();
    }
}
