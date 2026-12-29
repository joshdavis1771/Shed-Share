using FluentValidation;
using ShedShare.Api.Contracts;

namespace ShedShare.Api.Validation;

public class UploadLinkRequestValidator : AbstractValidator<UploadLinkRequest>
{
  public UploadLinkRequestValidator()
  {
    RuleFor(r => r.FileName).NotEmpty().MaximumLength(200);
  }
}

public class AddPhotoRequestValidator : AbstractValidator<AddPhotoRequest>
{
  public AddPhotoRequestValidator()
  {
    RuleFor(r => r.BlobPath).NotEmpty().MaximumLength(300);
  }
}
