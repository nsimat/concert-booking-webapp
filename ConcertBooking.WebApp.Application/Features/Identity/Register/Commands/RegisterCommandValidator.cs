using FluentValidation;

namespace ConcertBooking.WebApp.Application.Features.Identity.Register.Commands;

internal class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(r => r.Email)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("{PropertyName} is required!");
        
        RuleFor(r => r.Password)
            .NotEmpty()
            .MinimumLength(8)
            .WithMessage("{PropertyName} must be at least 8 characters long!");
        
        RuleFor(r => r.FirstName)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("{PropertyName} must be at most 50 characters long!");
        
        RuleFor(r => r.LastName)
            .NotEmpty()
            .MaximumLength(50)
            .WithMessage("{PropertyName} must be at most 50 characters long!");
        
        RuleFor(r => r.PhoneNumber)
            .MaximumLength(20)
            .WithMessage("{PropertyName} must be at most 20 characters long!");
    }
}