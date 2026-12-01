using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Albetel_Bogdan_Lab2.Data;
using Albetel_Bogdan_Lab2.Models;

namespace Albetel_Bogdan_Lab2.Pages.Books;

public abstract class BookCategoriesPageModel(Albetel_Bogdan_Lab2Context db) : PageModel
{
    protected Albetel_Bogdan_Lab2Context Db { get; } = db;

    public IReadOnlyList<AssignedCategoryData> Categories { get; private set; } = [];

    [BindProperty]
    public int[] SelectedCategories { get; set; } = [];

    protected async Task LoadCategoriesAsync(IEnumerable<int> selected)
    {
        var ids = selected.ToHashSet();
        var categories = await Db.Category.AsNoTracking().OrderBy(x => x.CategoryName).ToListAsync();
        Categories = categories.Select(x => new AssignedCategoryData(x.ID, x.CategoryName, ids.Contains(x.ID))).ToList();
    }

    protected async Task UpdateBookCategoriesAsync(Book book)
    {
        var selected = await Db.Category.Where(x => SelectedCategories.Contains(x.ID))
            .Select(x => x.ID).ToListAsync();
        foreach (var link in book.BookCategories.Where(x => !selected.Contains(x.CategoryID)).ToList())
            book.BookCategories.Remove(link);

        var assigned = book.BookCategories.Select(x => x.CategoryID).ToHashSet();
        foreach (var categoryId in selected.Where(id => !assigned.Contains(id)))
            book.BookCategories.Add(new BookCategory { CategoryID = categoryId });
    }
}
