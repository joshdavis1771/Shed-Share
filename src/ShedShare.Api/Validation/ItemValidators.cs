using FluentValidation;
using ShedShare.Api.Contracts;

namespace ShedShare.Api.Validation;

public class CreateItemRequestValidator : AbstractValidator<CreateItemRequest>
{
  public CreateItemRequestValidator()
  {
    RuleFor(r => r.Name).NotEmpty().MaximumLength(100);
    RuleFor(r => r.Category).NotEmpty().MaximumLength(50);
    RuleFor(r => r.Notes).MaximumLength(2000);
    RuleFor(r => r.MaxDays)
      .InclusiveBetween(1, 30)
      .WithMessage("An item can be lent for 1 to 30 days at a time.");
  }
}

public class UpdateItemRequestValidator : AbstractValidator<UpdateItemRequest>
{
  public UpdateItemRequestValidator()
  {
    RuleFor(r => r.Name).NotEmpty().MaximumLength(100);
    RuleFor(r => r.Category).NotEmpty().MaximumLength(50);
    RuleFor(r => r.Notes).MaximumLength(2000);
    RuleFor(r => r.MaxDays)
      .InclusiveBetween(1, 30)
      .WithMessage("An item can be lent for 1 to 30 days at a time.");
  }
}

public class BlockDayRequestValidator : AbstractValidator<BlockDayRequest>
{
  public BlockDayRequestValidator()
  {
    RuleFor(r => r.Day).NotEmpty();
  }
}
