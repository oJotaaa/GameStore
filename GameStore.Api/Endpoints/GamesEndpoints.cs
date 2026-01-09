using System.Data.Common;
using FluentValidation;
using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Entities;
using GameStore.Api.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Endpoints;


public static class GamesEndpoints
{
    public static RouteGroupBuilder MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("games");

        // GET /games
        group.MapGet("/", async (GameStoreContext db) =>
        {
            return await db.Games
                .Include(game => game.Genre)
                .Select(game => game.ToGameSummaryDto())
                .AsNoTracking()
                .ToListAsync();
        });

        // POST /games
        group.MapPost("/", async (CreateGameDto newGame, GameStoreContext db, IValidator<CreateGameDto> validator) => 
        {
            var result = await validator.ValidateAsync(newGame);

            // Se o resultado NÃO for válido
            if (!result.IsValid)
            {
                return Results.ValidationProblem(result.ToDictionary());
            }
            
            // Converter DTO -> Entidade
            Game game = newGame.ToEntity();

            // Adicionar ao banco
            db.Games.Add(game);
            
            // Salvar as alterações
            await db.SaveChangesAsync();

            await db.Entry(game).Reference(g => g.Genre).LoadAsync();

            // Retornar 201 Created
            return Results.Created($"/games/{game.Id}", game.ToGameSummaryDto());
        });

        // PUT /games/1
        group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext db, IValidator<UpdateGameDto> validator) =>
        {
            var result = await validator.ValidateAsync(updatedGame);

            // Se o resultado NÃO for válido
            if (!result.IsValid)
            {
                return Results.ValidationProblem(result.ToDictionary());
            }
            
            // Busca o jogo existente pelo ID
            var existingGame = await db.Games.FindAsync(id);

            // Se não encontrar, retorna erro 404
            if (existingGame is null)
            {
                return Results.NotFound();
            }

            // Atualiza os dados
            existingGame.Name = updatedGame.Name;
            existingGame.GenreId = updatedGame.GenreId;
            existingGame.Price = updatedGame.Price;
            existingGame.ReleaseDate = updatedGame.ReleaseDate;

            // Salva as alterações
            await db.SaveChangesAsync();

            // Retorna 204 No Content (Sucesso)
            return Results.NoContent();
        });

        // DELETE /games/1
        group.MapDelete("/{id}", async (int id, GameStoreContext db) =>
        {
            var existingGame = await db.Games.FindAsync(id);

            if (existingGame is null)
            {
                return Results.NotFound();
            }

            db.Games.Remove(existingGame);

            await db.SaveChangesAsync();

            return Results.NoContent();
        });

        return group;
    }
    public static RouteGroupBuilder MapGenresEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("genres");

        group.MapGet("/", async (GameStoreContext db) =>
        {
            return await db.Genres
                        .Select(genre => new GenreDto(genre.Id, genre.Name))
                        .AsNoTracking()
                        .ToListAsync();
        });

        return group;
    }
}
