using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRepositories(builder.Configuration);

builder.Services.AddScoped<IValidator<CreateGameDto>, CreateGameDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateGameDto>, UpdateGameDtoValidator>();

var app = builder.Build();

app.MapGamesEndpoints();
app.MapGenresEndpoints();

app.Run();
