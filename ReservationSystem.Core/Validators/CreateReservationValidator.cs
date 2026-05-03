using FluentValidation;
using ReservationSystem.Core.DTOs;

namespace ReservationSystem.Core.Validators
{
    public class CreateReservationValidator : AbstractValidator<CreateReservationDto>
    {
        private static readonly TimeSpan MaxDuration = TimeSpan.FromHours(4);
        public CreateReservationValidator()
        {
            RuleFor(x => x.ResourceId)
                .GreaterThan(0)
                .WithMessage("Resource is required");

            RuleFor(x => x.StartTime)
                .Must(t => t > DateTime.UtcNow)
                .WithMessage("StartTime must be in the future (UTC).");

            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime)
                .WithMessage("EndTime must be greater than StartTime.");

            RuleFor(x => x)
                .Must(x => (x.EndTime - x.StartTime) <= MaxDuration)
                .WithMessage("Reservation duration must not exceed 4 hours.");
        }
    }
}
