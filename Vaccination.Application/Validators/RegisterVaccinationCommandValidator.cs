using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vaccination.Application.Commands;
using Vaccination.Domain.Entities;
using Vaccination.Domain.Interfaces;

public class RegisterVaccinationCommandValidator : AbstractValidator<RegisterVaccinationCommand>
{
    public RegisterVaccinationCommandValidator(IRepository Repository)
    {
        RuleFor(x => x.VaccineId)
            .GreaterThan(0).WithMessage("A vacina é obrigatória.");

        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("O paciente é obrigatório.");

        RuleFor(x => x.Dose)
            .GreaterThan(0).WithMessage("A dose deve ser pelo menos 1.");

        RuleFor(x => x.DateApplied)
            .NotEmpty().WithMessage("A data de aplicação é obrigatória.")
            .GreaterThan(DateTime.MinValue).WithMessage("A data de aplicação é inválida.");

        RuleFor(x => x).CustomAsync(async (cmd, ctx, ct) =>
        {
            var exists = await Repository.Query<VaccinationDTO>()
                .AsNoTracking()
                .AnyAsync(v =>
                    v.VaccineId == cmd.VaccineId &&
                    v.UserId == cmd.UserId &&
                    v.Dose == cmd.Dose, ct);

            if (exists)
                ctx.AddFailure("Já existe um registro de vacinação para este paciente com essa dose dessa vacina.");
        });
    }
}