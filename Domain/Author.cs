namespace Domain;

public class Author
{
    public int Id { get; set; }

    public string Name { get; set; }

    // propriété de navigation
    public ICollection<Book> Books { get; set; } = new List<Book>();

    // exercice student
    // crée auteur
    // delete auteur
    // update auteur
    // récuperer auteur avec ses livre
    // récuperer tout les auteur sans ses livres
    // récuperer tout les auteurs avec tout leurs livres

}
