using FluentValidation;
using Vaccination.Application.Commands;

public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome do paciente é obrigatório.")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("O nome do paciente não pode estar vazio ou só com espaços.");
    }
}