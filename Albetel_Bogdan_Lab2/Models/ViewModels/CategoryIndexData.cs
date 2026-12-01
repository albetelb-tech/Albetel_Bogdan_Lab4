namespace Albetel_Bogdan_Lab2.Models.ViewModels;

public class CategoryIndexData
{
    public IReadOnlyList<Category> Categories { get; init; } = [];
    public Category? Selected { get; init; }
    public IReadOnlyList<Book> Books { get; init; } = [];
}
