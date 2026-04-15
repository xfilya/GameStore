using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;

public record CreateGameDto(
    [Required] [StringLength(50)] string Title, 
    [Required] [StringLength(50)] string Genre, 
    [Range(1, 1000)] decimal Price, 
    DateTime ReleaseDate);