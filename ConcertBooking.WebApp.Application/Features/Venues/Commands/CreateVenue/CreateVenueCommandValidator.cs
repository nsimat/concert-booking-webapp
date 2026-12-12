using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.CreateVenue;

internal class CreateVenueCommandValidator : AbstractValidator<CreateVenueCommand>
{
    public CreateVenueCommandValidator()
    {
        RuleFor(v => v.Name)
            .NotEmpty()
            .WithMessage("Venue name is required.")
            .MaximumLength(100)
            .WithMessage("Venue name must not exceed 100 characters.");

        RuleFor(v => v.Address)
            .NotEmpty()
            .WithMessage("Venue address is required.")
            .MaximumLength(200)
            .WithMessage("Venue address must not exceed 200 characters.");

        RuleFor(v => v.SeatCapacity)
            .GreaterThan(0)
            .WithMessage("Seat capacity must be greater than zero.");
    }
}
