using FluentValidation;
using ShedShare.Api.Contracts;

namespace ShedShare.Api.Validation;

public class UpdateMeRequestValidator : AbstractValidator<UpdateMeRequest>
{
  public UpdateMeRequestValidator()
  {
    RuleFor(r => r.DisplayName).NotEmpty().MaximumLength(100);
  }
}
