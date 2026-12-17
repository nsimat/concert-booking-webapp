using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetAvailableTicketsForConcert;

internal class GetAvailableTicketsForConcertQueryHandler(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IMapper mapper)
    : IRequestHandler<GetAvailableTicketsForConcertQuery, Result<AvailableTicketVm>>
{
    public async Task<Result<AvailableTicketVm>> Handle(GetAvailableTicketsForConcertQuery request, CancellationToken cancellationToken)
    {
        // Retrieve the concert details from the database using the provided ID
        Concert? concert = await unitOfWork.ConcertRepository.GetByIdAsync(request.ConcertId, cancellationToken);
        if (concert is null)
        {
            return ConcertErrors.ConcertNotFound(request.ConcertId);
        }

        // Retrieve all available seats for the concert from the database using the provided concert ID
        var allSeats = Enumerable.Range(1, concert.Venue.SeatCapacity).ToList();

        IEnumerable<int> bookedTickets = await unitOfWork
            .TicketRepository
            .GetBookedTicketsForConcert(concert.Id, cancellationToken);

        var availableSeats = allSeats.Except(bookedTickets).ToList();

        // Map the tickets to the TicketVm and return the result wrapped in a Result object
        var viewModel = new AvailableTicketVm
        {
            ConcertId = concert.Id,
            ConcertName = concert.Title,
            AvailableSeats = availableSeats
        };
        return viewModel;
    }
}
