using FluentValidation;

namespace GameStore.Api.Dtos;

public class UpdateGameDtoValidator : AbstractValidator<UpdateGameDto>
{
    public UpdateGameDtoValidator()
    {
        RuleFor(dto => dto.Name).NotEmpty().Length(1, 100);

        RuleFor(dto => dto.GenreId).NotEqual(0).NotEmpty();

        RuleFor(dto => dto.Price).GreaterThan(0);

        RuleFor(dto => dto.ReleaseDate).NotEmpty();
    }
}