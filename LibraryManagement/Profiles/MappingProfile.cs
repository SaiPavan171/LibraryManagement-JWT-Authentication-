using AutoMapper;
using LibraryManagement.DataAccess.Entities;
using LibraryManagement.Models.DTOs;

namespace LibraryManagement.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookResponse>()
                .ForMember(dest => dest.CategoryName, opt =>
                opt.MapFrom(src => src.Category.Name));
            CreateMap<BookCreate, Book>().ReverseMap();
            CreateMap<CategoryUpdate, Category>()
                .ForMember(dest => dest.Name,
                opt => opt.Condition(src => src.Name != null));
            CreateMap<CategoryCreate, Category>().ReverseMap();
            CreateMap<Category, CategoryResponse>().ReverseMap();
            CreateMap<BorrowRecord, BorrowReturn>()
                .ForMember(dest => dest.BookId, opt =>
                opt.MapFrom(src => src.BookId))
                .ForMember(dest => dest.BookTitle, opt =>
                opt.MapFrom(src => src.Book.Title));
            CreateMap<BorrowRequest, BorrowRecord>().ReverseMap();
            CreateMap<UserRegister, User>()
                .ForMember(dest => dest.PasswordHash,
                opt => opt.MapFrom(src => src.Password)).ReverseMap();
        }
    }
}
