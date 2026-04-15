using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record UpdateGameDto(
    [Required] [StringLength(50)] string Title,
    [Required] [StringLength(50)] string Genre,
    [Range(1, 1000)] decimal Price,
    DateTime ReleaseDate);