using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.CreateBooking;

internal class CreateBookingCommandValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingCommandValidator()
    {
        RuleFor(b => b.ConcertId)
            .NotEmpty()
            .WithMessage("{PropertyName} is required!");

        RuleFor(b => b.SelectedSeats)
            .NotEmpty()
            .WithMessage("{PropertyName} is required!");
    }
}
