using AutoMapper;
using BookApi.DTOs;
using BookApi.Entities;

namespace BookApi.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Book → BookReadDto (använder konstruktorn)
        CreateMap<Book, BookReadDto>()
            .ConstructUsing(src => new BookReadDto(
                src.Id,
                src.Title,
                src.Isbn,
                src.PublishedYear,
                src.PublisherId,
                src.Publisher != null ? src.Publisher.Name : null,
                src.BookAuthors.Select(ba =>
                    new AuthorMiniDto(
                        ba.Author.Id,
                        ba.Author.FirstName + " " + ba.Author.LastName
                    )
                )
            ));

        // BookCreateDto → Book
        CreateMap<BookCreateDto, Book>()
            .ForMember(dest => dest.BookAuthors, opt => opt.Ignore())
            .ForMember(dest => dest.Publisher, opt => opt.Ignore());

        // BookUpdateDto → Book
        CreateMap<BookUpdateDto, Book>()
            .ForMember(dest => dest.BookAuthors, opt => opt.Ignore())
            .ForMember(dest => dest.Publisher, opt => opt.Ignore());

        // Author → AuthorReadDto (använder konstruktorn)
        CreateMap<Author, AuthorReadDto>()
            .ConstructUsing(src => new AuthorReadDto(
                src.Id,
                src.FirstName,
                src.LastName,
                src.BirthDate
            ));

        CreateMap<AuthorCreateDto, Author>();
        CreateMap<AuthorUpdateDto, Author>();

        // Publisher → PublisherReadDto (använder konstruktorn)
        CreateMap<Publisher, PublisherReadDto>()
            .ConstructUsing(src => new PublisherReadDto(
                src.Id,
                src.Name,
                src.Country
            ));

        CreateMap<PublisherCreateDto, Publisher>();
        CreateMap<PublisherUpdateDto, Publisher>();
    }
}