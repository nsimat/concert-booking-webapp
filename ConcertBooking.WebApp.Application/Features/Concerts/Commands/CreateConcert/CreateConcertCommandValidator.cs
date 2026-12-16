using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.CreateConcert;

internal class CreateConcertCommandValidator : AbstractValidator<CreateConcertCommand>
{
    public CreateConcertCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(200)
            .WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("Description cannot exceed 1000 characters.");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(200)
            .WithMessage("Image URL cannot exceed 200 characters.");

        RuleFor(x => x.DateTime)
            .GreaterThan(DateTimeOffset.Now)
            .WithMessage("Date and time must be in the future.");

        RuleFor(x => x.VenueId)
            .NotEmpty()
            .WithMessage("Venue ID is required.");

        RuleFor(x => x.ArtistId)
            .NotEmpty()
            .WithMessage("Artist ID is required.");
    }

}
