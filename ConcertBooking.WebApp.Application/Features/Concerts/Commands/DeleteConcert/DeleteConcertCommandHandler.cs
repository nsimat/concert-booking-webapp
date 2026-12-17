using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using ConcertBooking.WebApp.Domain.Entities;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.DeleteConcert;

internal class DeleteConcertCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IUtilityService utilityService)
    : IRequestHandler<DeleteConcertCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(DeleteConcertCommand request, CancellationToken cancellationToken)
    {
        // 3. Check if the concert exists in the database
        Concert? concert = await unitOfWork.ConcertRepository.GetByIdAsync(request.ConcertId, cancellationToken);
        if(concert is null)
        {
            return ConcertErrors.ConcertNotFound(request.ConcertId);
        }

        // 4. Delete the image associated with the concert if it exists
        if(!string.IsNullOrEmpty(concert.ImageUrl))
        {
            await utilityService.DeleteImage("concerts", concert.ImageUrl);
        }

        // 5. Delete the concert from the database
        await unitOfWork.ConcertRepository.DeleteAsync(concert, cancellationToken);

        // 6. Return a success result
        return Unit.Value;
    }
}
