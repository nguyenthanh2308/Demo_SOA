namespace LibHub.Books.API.DTOs;
public record BookCreateDto(string ISBN, string Title, string Author, string? Genre, string? Description);
public record BookUpdateDto(string Title, string Author, string? Genre, string? Description);
public record CopyChangeDto(int Count);
