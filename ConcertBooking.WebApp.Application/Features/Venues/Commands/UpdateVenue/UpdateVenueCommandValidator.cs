using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Venues.Commands.UpdateVenue;

public class UpdateVenueCommandValidator : AbstractValidator<UpdateVenueCommand>
{
    public UpdateVenueCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required.")
            .MaximumLength(100)
            .WithMessage("Name cannot exceed 100 characters.");

        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("Address is required.")
            .MaximumLength(200)
            .WithMessage("Address cannot exceed 200 characters.");

        RuleFor(x => x.SeatCapacity)
            .GreaterThan(0)
            .WithMessage("Seat capacity must be greater than zero.");
    }
}
