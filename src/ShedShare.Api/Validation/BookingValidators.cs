using FluentValidation;
using ShedShare.Api.Contracts;

namespace ShedShare.Api.Validation;

public class CreateBookingRequestValidator : AbstractValidator<CreateBookingRequest>
{
  public CreateBookingRequestValidator()
  {
    RuleFor(r => r.StartDate).NotEmpty();
    RuleFor(r => r.EndDate)
      .NotEmpty()
      .GreaterThan(r => r.StartDate)
      .WithMessage("The return day must be after the pick-up day.");
  }
}

public class JoinWaitlistRequestValidator : AbstractValidator<JoinWaitlistRequest>
{
  public JoinWaitlistRequestValidator()
  {
    RuleFor(r => r.StartDate).NotEmpty();
    RuleFor(r => r.EndDate)
      .NotEmpty()
      .GreaterThan(r => r.StartDate)
      .WithMessage("The return day must be after the pick-up day.");
  }
}

public class ExtendBookingRequestValidator : AbstractValidator<ExtendBookingRequest>
{
  public ExtendBookingRequestValidator()
  {
    RuleFor(r => r.NewEndDate).NotEmpty();
  }
}

public class HandoverRequestValidator : AbstractValidator<HandoverRequest>
{
  public HandoverRequestValidator()
  {
    RuleFor(r => r.Kind).IsInEnum();
    RuleFor(r => r.Note).MaximumLength(1000);
    RuleFor(r => r.PhotoBlobPath).MaximumLength(300);
  }
}
