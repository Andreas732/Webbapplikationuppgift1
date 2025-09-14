namespace BookApi.DTOs;

public record AuthorReadDto(int Id, string FirstName, string LastName, DateTime? BirthDate);
public record AuthorCreateDto(string FirstName, string LastName, DateTime? BirthDate);
public record AuthorUpdateDto(string FirstName, string LastName, DateTime? BirthDate);