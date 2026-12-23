namespace Domain;


/// <summary>
///  DDD => domain driven design
///  // centraliser les régle métier dans notre classe
///  // parler le même language que le BA product owner ou même client
///  // La classe est maitre de son intégrité
///  // et personne à l'extérieur peut y toucher
/// </summary>
public class Book
{
    protected Book() // constructeur vide qu'a besoin Efcore
    {
        
    }
    public Book(string title, int authorId, decimal price, ICollection<Category> categories)
    {
        Title = title;
        AuthorId = authorId;
        Price = price;
        Categories = categories;
    }

    public int Id { get; private set; }

    public string Title { get; private set; }

    public int AuthorId { get; private set;  }

    public Author Author { get; private set; }
    public decimal Price { get; private set; }

    public ICollection<Category> Categories { get; private set; } = new List<Category>();

    public void Update(string title, decimal price, List<Category> categories)
    {
        // pas oublier les check
        Title = title;
        Price = price;
        Categories = categories; 
    }

}
