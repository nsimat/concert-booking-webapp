using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Commands.BookTickets;

internal class BookTicketsCommandValidator : AbstractValidator<BookTicketsCommand>
{
    public BookTicketsCommandValidator()
    {
        RuleFor(b => b.ConcertId)
            .NotEmpty()
            .WithMessage("ConcertId is required");

        RuleFor(b => b.SelectedSeats)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("SelectedSeats cannot be null")
            .NotEmpty()
            .WithMessage("At least one seat must be selected");
    }
}
