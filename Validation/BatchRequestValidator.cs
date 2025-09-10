using FluentValidation;
using GeoBatch.Api.Models;
using System.Net;

namespace GeoBatch.Api.Validation;

public class BatchRequestValidator : AbstractValidator<BatchRequest>
{
    public BatchRequestValidator()
    {
        RuleFor(x => x.Ips)
            .NotEmpty().WithMessage("You must provide at least one IP.")
            .Must(list => list.All(ip => IPAddress.TryParse(ip, out _)))
            .WithMessage("One or more IPs are invalid.");
    }
}
