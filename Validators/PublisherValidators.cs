using BookApi.DTOs;
using FluentValidation;

namespace BookApi.Validators;

public class PublisherCreateDtoValidator : AbstractValidator<PublisherCreateDto>
{
    public PublisherCreateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
public class PublisherUpdateDtoValidator : AbstractValidator<PublisherUpdateDto>
{
    public PublisherUpdateDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}