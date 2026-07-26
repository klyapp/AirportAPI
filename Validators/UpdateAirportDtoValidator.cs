using AirportAPI.DTOs;
using FluentValidation;

namespace AirportAPI.Validators;

public class UpdateAirportDtoValidator : AbstractValidator<UpdateAirportDto>
{
    public UpdateAirportDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.City)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Country)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.IataCode)
            .NotEmpty()
            .Length(3);
    }
}