namespace DevSecops_Efcore.Dtos;

public record AuthorCreateDto(string Name);

public record AuthorUpdateDto(string Name);

public record AuthorDto(int Id, string Name);

public record BookDto(int Id, string Title, decimal Price);

public record AuthorWithBooksDto(int Id, string Name, List<BookDto> Books);
