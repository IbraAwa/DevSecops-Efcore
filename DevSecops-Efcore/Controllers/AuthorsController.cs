using DevSecops_Efcore.Dtos;
using Domain;
using Infrastructure.Efcore.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DevSecops_Efcore.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController(BibliothequeDbContext context) : ControllerBase
{
    // GET api/authors
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        // TODO récupérer tous les auteurs SANS leurs livres
        // -> List<AuthorDto>
        throw new NotImplementedException();
    }

    // GET api/authors/with-books
    [HttpGet("with-books")]
    public async Task<IActionResult> GetAllWithBooks()
    {
        // TODO récupérer tous les auteurs AVEC tous leurs livres
        // -> List<AuthorWithBooksDto>
        // attention au N+1 (cf. BooksController.GetAllWithCategory)
        throw new NotImplementedException();
    }

    // GET api/authors/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdWithBooks(int id)
    {
        // TODO récupérer UN auteur avec ses livres
        // -> AuthorWithBooksDto
        // si l'auteur n'existe pas -> NotFound
        throw new NotImplementedException();
    }

    // POST api/authors
    [HttpPost]
    public async Task<IActionResult> Create(AuthorCreateDto dto)
    {
        // TODO créer un auteur
        // -> Add + SaveChanges, renvoyer l'Id généré
        throw new NotImplementedException();
    }

    // PUT api/authors/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorUpdateDto dto)
    {
        // TODO mettre à jour un auteur
        // -> le récupérer, si null -> NotFound, modifier le nom, SaveChanges
        throw new NotImplementedException();
    }

    // DELETE api/authors/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // TODO supprimer un auteur
        // -> si null -> NotFound, Remove + SaveChanges
        // question : que se passe-t-il si l'auteur a encore des livres ?
        // (regarde le OnDelete dans BookConfiguration)
        throw new NotImplementedException();
    }
}
