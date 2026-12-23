using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Queries.GetBookedSeatsForConcert;

internal class GetBookedSeatsForConcertQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetBookedSeatsForConcertQuery, Result<List<string>>>
{
    public async Task<Result<List<string>>> Handle(GetBookedSeatsForConcertQuery request, CancellationToken cancellationToken)
    {
        // 0. Check if the concert exists in the database. If not, return an error result.
        Concert? concert = await unitOfWork.ConcertRepository.GetByIdAsync(request.ConcertId, cancellationToken);
        if (concert == null)
        {
            return ConcertErrors.ConcertNotFound(request.ConcertId);
        }

        // 1. Retrieve the booked seats for the specified concert from the database.
       IEnumerable<string> bookedSeats = await unitOfWork.TicketRepository.GetBookedTicketsForConcert(request.ConcertId, cancellationToken);

        // 2. Return the list of booked seat numbers wrapped in a Result object.
        return bookedSeats.ToList();
    }
}
