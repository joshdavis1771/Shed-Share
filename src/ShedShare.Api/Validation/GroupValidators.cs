using FluentValidation;
using ShedShare.Api.Contracts;
using ShedShare.Core.Services;

namespace ShedShare.Api.Validation;

public class CreateGroupRequestValidator : AbstractValidator<CreateGroupRequest>
{
  public CreateGroupRequestValidator()
  {
    RuleFor(r => r.Name).NotEmpty().MaximumLength(100);
  }
}

public class JoinGroupRequestValidator : AbstractValidator<JoinGroupRequest>
{
  public JoinGroupRequestValidator()
  {
    RuleFor(r => r.InviteCode)
      .NotEmpty()
      .Must(code => code.Trim().Length == InviteCode.Length)
      .WithMessage($"An invite code is {InviteCode.Length} characters.");
  }
}
