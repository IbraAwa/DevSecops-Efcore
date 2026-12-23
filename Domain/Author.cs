namespace Domain;

public class Author
{
    public int Id { get; set; }

    public string Name { get; set; }

    // propriété de navigation

    public ICollection<Book> Books { get; set; } = new List<Book>();

}
