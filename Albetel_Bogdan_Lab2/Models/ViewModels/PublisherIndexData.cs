namespace Albetel_Bogdan_Lab2.Models.ViewModels;

public class PublisherIndexData
{
    public IReadOnlyList<Publisher> Publishers { get; init; } = [];
    public Publisher? Selected { get; init; }
    public IReadOnlyList<Book> Books { get; init; } = [];
}
