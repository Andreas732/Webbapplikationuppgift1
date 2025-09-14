using BookApi.DTOs;
using FluentValidation;

namespace BookApi.Validators;

public class CreateBookDtoValidator : AbstractValidator<BookCreateDto>
{
    public CreateBookDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Isbn).Matches(@"^\d{10}(\d{3})?$").When(x => !string.IsNullOrWhiteSpace(x.Isbn))
            .WithMessage("ISBN måste vara 10 eller 13 siffror.");
        RuleFor(x => x.PublishedYear).InclusiveBetween(1400, DateTime.UtcNow.Year).When(x => x.PublishedYear.HasValue);
    }
}

public class UpdateBookDtoValidator : AbstractValidator<BookUpdateDto>
{
    public UpdateBookDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Isbn).Matches(@"^\d{10}(\d{3})?$").When(x => !string.IsNullOrWhiteSpace(x.Isbn));
        RuleFor(x => x.PublishedYear).InclusiveBetween(1400, DateTime.UtcNow.Year).When(x => x.PublishedYear.HasValue);
    }
}

public class BookFromIsbnDtoValidator : AbstractValidator<BookFromIsbnDto>
{
    public BookFromIsbnDtoValidator()
    {
        RuleFor(x => x.Isbn).NotEmpty().Matches(@"^\d{10}(\d{3})?$");
    }
}