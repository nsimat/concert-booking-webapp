using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Contracts.Persistence;
using ConcertBooking.WebApp.Application.Features.Concerts.ConcertErrorsCatalog;
using ConcertBooking.WebApp.Domain.Common;
using MediatR;

namespace ConcertBooking.WebApp.Application.Features.Concerts.Commands.DeleteConcert;

internal class DeleteConcertCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser)
    : IRequestHandler<DeleteConcertCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(DeleteConcertCommand request, CancellationToken cancellationToken)
    {
        // 1. Check i the current user is authenticated
        if(!currentUser.IsAuthenticated || !Guid.TryParse(request.ConcertId.ToString(), out _))
        {
            return ConcertErrors.NotAuthenticated;
        }

        // 2. Check if the current user has the necessary permissions to delete a concert
        if(!currentUser.IsInRole("Admin") && !currentUser.IsInRole("Manager"))
        {
            return ConcertErrors.NotAuthorized;
        }

        // 3. Check if the concert exists in the database
        var concert = await unitOfWork.ConcertRepository.GetByIdAsync(request.ConcertId, cancellationToken);
        if(concert is null)
        {
            return ConcertErrors.ConcertNotFound(request.ConcertId);
        }

        // 4. Delete the concert from the database
        await unitOfWork.ConcertRepository.DeleteAsync(concert, cancellationToken);

        // 5. Return a success result
        return Unit.Value;
    }
}
