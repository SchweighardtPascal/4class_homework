namespace Core.DataTransferObjects;

public record SudokuDto(int Id, string Content, string? Description, int CategoryId);