using DevSecops_Efcore.Dtos;
using Domain;
using Infrastructure.Efcore.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevSecops_Efcore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(BibliothequeDbContext context) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // récupérer les livres mais sans leur catégoreis
        var books = await context.Books.ToListAsync();

        return Ok(books);
    }

    [HttpGet("WithCategories")]
    public async Task<IActionResult> GetAllWithCategory()
    {
        // DISCLAIMER ATTENTION AU N+1
        // SA RALENTI A FOND VOTRE REQUETE
        // POURQUOI ?
        // POUR CHAQUE LIVRE VOUS ALLER FAIRE UNE REQUETE POUR SAVOIR
        // LES CATEGORIES ASSOCI2
        // si vous avez 100 livre vous faite 100 requete

        //var books = await context.Books.ToListAsync();

        //var result = new List<BookWithCategoriesDto>();

        //foreach (var book in books)
        //{
        //    // + 1 requête PAR livre : c'est le N+1 !
        //    var categories = await context.Categories
        //        .Where(c => c.Books.Any(b => b.Id == book.Id))
        //        .Select(c => new CategoryDto(c.Id, c.Name))
        //        .ToListAsync();

        //    result.Add(new BookWithCategoriesDto(
        //        book.Id, book.Title, book.Price, categories));
        //}

        //"SELECT * FROM Books  AS  bo LEFT JOIN Category AS Ca" +
        //    "ON bo.Id == Ca.Id";

        var books = await context.Books.Include(b => b.Categories)
            .Select(book => new BookWithCategoriesDto(
                book.Id,
                book.Title,
                book.Price,
                book.Categories.Select(category =>
                    new CategoryDto(category.Id, category.Name)
                    ).ToList()
                ))
            .ToListAsync();

        return Ok(books);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        // va trouver le premier ne renvoie aucune erreur
        // si il y'a deux livre avec le même Id
        //Book? book = await context.Books
        //    .FirstOrDefaultAsync(book => book.Id == id);

        // si il trouve deux livre avec le même Id
        // lance une exception
        Book? book = await context.Books
            .SingleOrDefaultAsync(book => book.Id == id);

        if (book is null)
        {
            return BadRequest(new { Message = "Le livre n'existe pas" });
        }

        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create(BookCreateDto dto)
    {
        IEnumerable<Category> categories = await context.Categories
            .Where(category => 
            dto.CategoryIds.Any(categoryId => categoryId == category.Id))
            .ToListAsync();

        // Efcore peut via L'id de l'auteur faire le lien (AuteurId)
        // Mais peut aussi faire le lien via la propriété de navigation (Categories)
        Book book = new(dto.Title, dto.AuthorId, dto.Price, categories.ToList());

        await context.Books.AddAsync(book);
        context.SaveChanges();

        return NoContent();

    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookUpdateDto dto)
    {

        // le singleOrDefault
        // envoie une exception si deux livre ont le même Id
        Book? book = await context.Books
            .SingleOrDefaultAsync(b => b.Id == id);

        if(book is null)
        {
            throw new Exception($"Le livre avec l'id {id} est introuvable");
        }

        IEnumerable<Category> categories = await context.Categories
            .Where(category =>
            dto.CategoryIds.Any(categoryId => categoryId == category.Id))
            .ToListAsync();

        book.Update(dto.Title, dto.Price, categories.ToList());
        context.SaveChanges();

        return Ok(book);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await context.Books.Where(b => b.Id == id).ExecuteDeleteAsync();

        return NoContent();
    }

    // ------------------------------------------------------------------
    // Démo transaction : plusieurs SaveChanges dans UNE transaction.
    //
    // Un seul SaveChanges est déjà atomique (EF ouvre sa propre transaction).
    // BeginTransaction sert quand on a besoin de PLUSIEURS SaveChanges
    // (ex : récupérer l'Id généré d'un auteur avant de créer ses livres)
    // et qu'on veut que tout passe ou que rien ne passe.
    //
    // POST api/books/transaction-demo?fail=false -> tout est commit
    // POST api/books/transaction-demo?fail=true  -> doublon (AuthorId, Title)
    //      viole l'index unique -> rollback -> l'auteur et le 1er livre
    //      n'existent pas en base, les prix ne sont pas modifiés
    // ------------------------------------------------------------------
    [HttpPost("transaction-demo")]
    public async Task<IActionResult> TransactionDemo(bool fail = false)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            // 1) CREATE : un auteur -> SaveChanges pour obtenir son Id
            var author = new Author { Name = $"Auteur démo {DateTime.Now:HHmmss}" };
            context.Authors.Add(author);

            // au lieu de faire save change a la fin je le fais à chaque étape
            // pour récuper les Id générer par la db
            await context.SaveChangesAsync();

            // 2) CREATE : des livres qui utilisent l'Id généré à l'étape 1
            // context.Books.Add(new Book { Title = "Livre A", Price = 10, AuthorId = author.Id });
           // context.Books.Add(new Book { Title = fail ? "Livre A" : "Livre B", Price = 20, AuthorId = author.Id });
            await context.SaveChangesAsync(); // fail=true -> DbUpdateException ici

            // 3) UPDATE : +10% sur tous les livres existants
            var books = await context.Books.ToListAsync();
            foreach (var book in books)
                //book.Price *= 1.10m;
            await context.SaveChangesAsync();

            await transaction.CommitAsync();
            return Ok($"Commit OK : auteur {author.Id} créé, {books.Count} prix mis à jour");
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();

            // la base est revenue en arrière, mais le ChangeTracker garde encore
            // les entités en mémoire : on le vide pour repartir propre
            context.ChangeTracker.Clear();

            return BadRequest($"Rollback : {ex.InnerException?.Message ?? ex.Message}");
        }
    }
}
