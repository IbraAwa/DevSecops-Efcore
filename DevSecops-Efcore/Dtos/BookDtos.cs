namespace DevSecops_Efcore.Dtos;

public record BookCreateDto(string Title, decimal Price, int AuthorId, List<int> CategoryIds);

public record BookUpdateDto(string Title, decimal Price, List<int> CategoryIds);

public record CategoryDto(int Id, string Name);

public record BookWithCategoriesDto(
    int Id,
    string Title,
    decimal Price,
    List<CategoryDto> Categories);