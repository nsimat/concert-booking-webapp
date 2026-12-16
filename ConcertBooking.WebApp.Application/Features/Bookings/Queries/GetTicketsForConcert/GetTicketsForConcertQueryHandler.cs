using AutoMapper;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Bookings.Queries.GetTicketsForConcert;

internal class GetTicketsForConcertQueryHandler(
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<GetTicketsForConcertQuery, Result<List<DashboardVm>>>
{
    public async Task<Result<List<DashboardVm>>> Handle(GetTicketsForConcertQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Booking> booking = await unitOfWork.BookingRepository.GetAllBookingForConcertAsync(request.ConcertId, cancellationToken);

        var viewModel = booking.Select(b => new DashboardVm
        {
            UserName = b.Customer.LastName,
            ConcertName = b.Concert.Title,
            SeatNumber = string.Join(", ", b.Tickets.Select(ticket => ticket.SeatNumber))
        }).ToList();
        return viewModel;
    }
}
