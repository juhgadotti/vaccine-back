using FluentValidation;
using MediatR;
using MediatR.Pipeline;

public class ValidationBehavior<TRequest> : IRequestPreProcessor<TRequest> where TRequest : class
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        => _validators = validators;

    public async Task Process(
        TRequest request,      
        CancellationToken ct)
    {
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var failures = (await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, ct))))
                           .SelectMany(r => r.Errors)
                           .Where(f => f is not null)
                           .ToList();

            if (failures.Count != 0)
                throw new ValidationException(failures);
        }
    }
}