using FluentValidation;
using Vaccination.Application.Commands;

public class RegisterVaccineCommandValidator : AbstractValidator<RegisterVaccineCommand>
{
    public RegisterVaccineCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome da vacina é obrigatório.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("O nome da vacina não pode estar vazio ou só com espaços.");

        RuleFor(x => x.Doses)
            .GreaterThanOrEqualTo(1).WithMessage("O número de doses deve ser pelo menos 1.");
    }
}