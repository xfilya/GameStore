using GameStore.Api.Dtos;

namespace GameStore.Api.EndPoints;

public static class GamesEndPoints
{
    private static readonly List<GameDto> games = new List<GameDto>
    {
        new GameDto(1, "The Legend of Zelda: Breath of the Wild", "Action-adventure", 59.99m, new DateTime(2017, 3, 3)),
        new GameDto(2, "God of War", "Action-adventure", 49.99m, new DateTime(2018, 4, 20)),
        new GameDto(3, "Red Dead Redemption 2", "Action-adventure", 59.99m, new DateTime(2018, 10, 26)),
        new GameDto(4, "The Witcher 3: Wild Hunt", "RPG", 39.99m, new DateTime(2015, 5, 19)),
        new GameDto(5, "Minecraft", "Sandbox", 26.95m, new DateTime(2011, 11, 18))
    };

    public static void MapGameEndPoints(this WebApplication app)
    {
        var gamesGroup = app.MapGroup("/games");

        // Get all games
        gamesGroup.MapGet("/", () => games);

        // Get a game by ID
        gamesGroup.MapGet("/{id}", (int id) =>
        {
            var game = games.FirstOrDefault(g => g.Id == id);
            return game is not null ? Results.Ok(game) : Results.NotFound("Game not found");
        });

        // Add a new game
        gamesGroup.MapPost("/", (CreateGameDto gameDto) =>
        {
            var newGame = new GameDto(games.Count + 1, gameDto.Title, gameDto.Genre, gameDto.Price,
                gameDto.ReleaseDate);
            games.Add(newGame);
            return Results.Created($"/{newGame.Id}", newGame);
        });

        // Update a game
        gamesGroup.MapPut("/{id}", (int id, UpdateGameDto gameDto) =>
        {
            var game = games.FirstOrDefault(g => g.Id == id);
            if (game is null)
            {
                return Results.NotFound("Game to update not found");
            }

            var updatedGame = new GameDto(id, gameDto.Title, gameDto.Genre, gameDto.Price, gameDto.ReleaseDate);
            games[games.IndexOf(game)] = updatedGame;
            return Results.Ok(updatedGame);
        });

        gamesGroup.MapDelete("/{id}", (int id) =>
        {
            var game = games.FirstOrDefault(g => g.Id == id);
            if (game is null)
            {
                return Results.NotFound("Game to delete not found");
            }

            games.Remove(game);
            return Results.NoContent();
        });
    }
}