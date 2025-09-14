namespace BookApi.DTOs;

public record PublisherReadDto(int Id, string Name, string? Country);
public record PublisherCreateDto(string Name, string? Country);
public record PublisherUpdateDto(string Name, string? Country);