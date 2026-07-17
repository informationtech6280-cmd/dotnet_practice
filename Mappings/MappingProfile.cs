using practice_webAPI.DTOs.Brand;
using practice_webAPI.DTOs.Category;
using practice_webAPI.DTOs.Customer;
using practice_webAPI.DTOs.Product;
using practice_webAPI.Modals;
using AutoMapper;

namespace practice_webAPI.Mappings
{
    public class MappingProfile: Profile
    {
        public MappingProfile() 
        {
            // Product
            CreateMap<Product, ProductDto>()
    .ForMember(
        dest => dest.BrandName,
        opt => opt.MapFrom(src => src.Brands.Name)
    )
    .ForMember(
        dest => dest.CategoryName,
        opt => opt.MapFrom(src => src.Categories.Name)
    );

            CreateMap<Product, CreateProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();

            // Category
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();

            // Brand
            CreateMap<Brand, BrandDto>().ReverseMap();
            CreateMap<Brand, CreateBrandDto>().ReverseMap();
            CreateMap<Brand, UpdateBrandDto>().ReverseMap();

            // Customer
            CreateMap<Customer, CustomerDto>().ReverseMap();
            CreateMap<Customer, CreateCustomerDto>().ReverseMap();
            CreateMap<Customer, UpdateCustomerDto>().ReverseMap();

        }
    }
}
