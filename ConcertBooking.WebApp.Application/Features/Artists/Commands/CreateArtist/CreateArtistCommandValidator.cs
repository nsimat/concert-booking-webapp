using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Artists.Commands.CreateArtist;

public class CreateArtistCommandValidator : AbstractValidator<CreateArtistCommand>
{
    public CreateArtistCommandValidator()
    {
        RuleFor(x => x.StageName)
            .NotEmpty().WithMessage("Stage name is required.")
            .MaximumLength(100).WithMessage("Stage name cannot exceed 100 characters.");

        RuleFor(x => x.Bio)
            .MaximumLength(1000).WithMessage("Bio cannot exceed 1000 characters.");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(200).WithMessage("Image URL cannot exceed 200 characters.");
    }
}
