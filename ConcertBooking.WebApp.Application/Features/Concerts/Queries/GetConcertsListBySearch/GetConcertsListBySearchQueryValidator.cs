using FluentValidation;
using ConcertBooking.WebApp.Domain.Enums;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetConcertsListBySearch;

public class GetConcertsListBySearchQueryValidator : AbstractValidator<GetConcertsListBySearchQuery>
{
    public GetConcertsListBySearchQueryValidator()
    {
        RuleFor(x => x.Style)
            .Must(style => string.IsNullOrWhiteSpace(style) ||
                (Enum.TryParse<MusicalStyle>(style, true, out var value) && Enum.IsDefined(value)))
            .WithMessage("Style is not valid.");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("Page number must be greater than 0.");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("Page size must be greater than 0.");
    }

}
