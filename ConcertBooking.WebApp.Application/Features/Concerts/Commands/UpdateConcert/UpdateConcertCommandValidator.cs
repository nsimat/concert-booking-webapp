using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.UpdateConcert;

internal class UpdateConcertCommandValidator : AbstractValidator<UpdateConcertCommand>
{
    public UpdateConcertCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title cannot exceed 100 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

        RuleFor(x => x.ConcertDate)
            .NotEmpty().WithMessage("Concert date is required.")
            .GreaterThan(DateTime.Now).WithMessage("Concert date must be in the future.");

        RuleFor(x => x.VenueId)
            .NotEmpty().WithMessage("Venue ID is required.");

        RuleFor(x => x.ArtistId)
            .NotEmpty().WithMessage("Artist ID is required.");
    }
}
