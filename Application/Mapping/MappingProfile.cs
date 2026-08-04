using Application.ModelDTO;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            // Employee
            CreateMap<Employee, EmployeeDto>()
                .ReverseMap();



            // Expense
            CreateMap<Expense, ExpenseDto>()
                .ReverseMap();



       
            // Order Details

            CreateMap<OrderDetails, OrderDetailsDto>()
                .ReverseMap();


            CreateMap<OrderDetails, OrderDetailsUpdateDto>()
                .ReverseMap();



            CreateMap<OrderDetails, OrderDetailListDto>()
                .ForMember(
                    dest => dest.ProductName,
                    opt => opt.MapFrom(src =>
                        src.Products != null
                        ? src.Products.Name
                        : string.Empty)
                )
                .ForMember(
                    dest => dest.TotalPrice,
                    opt => opt.MapFrom(src =>
                        src.Quantity * src.UnitPrice)
                );

            // Orders

            CreateMap<Orders, OrderCreateDto>()
                .ReverseMap();


            CreateMap<Orders, OrderUpdateDto>()
                .ReverseMap();


            CreateMap<Orders, OrderListDto>()
                .ForMember(
                    dest => dest.TableNo,
                    opt => opt.MapFrom(src =>
                        src.Table != null
                        ? src.Table.TableNo
                        : 0)
                )
                .ForMember(
                    dest => dest.ProductCount,
                    opt => opt.MapFrom(src =>
                        src.OrderDetails != null
                        ? src.OrderDetails.Count
                        : 0)
                );


            // Payments

            CreateMap<Payments, PaymentListDto>()
                .ReverseMap();

            CreateMap<Payments, PaymentCreateDto>()
                .ReverseMap();



            // Product Category

            CreateMap<ProductCategories, ProductCategoryDto>()
                .ReverseMap();


            CreateMap<ProductCategories, ProductCategoryUpdateDto>()
                .ReverseMap();


            CreateMap<ProductCategories, ProductCategoryDetailDto>()
                .ForMember(
                    dest => dest.Products,
                    opt => opt.MapFrom(src => src.Products)
                );



            // Products

            CreateMap<Products, ProductDto>()
                .ReverseMap();


            CreateMap<Products, ProductListDto>()
                .ForMember(
                    dest => dest.CategoryName,
                    opt => opt.MapFrom(src =>
                        src.ProductCategories != null
                        ? src.ProductCategories.Name
                        : string.Empty)
                );



            // Recipes

            CreateMap<Recipes, RecipesDto>()
                .ReverseMap();


            CreateMap<Recipes, RecipesUpdateDto>()
                .ReverseMap();


            CreateMap<Recipes, RecipeListDto>();
               
                // Reservation

            CreateMap<Reservation, ReservationDto>()
                .ReverseMap();


            CreateMap<Reservation, ReservationUpdateDto>()
                .ReverseMap();



            // Stocks

            CreateMap<Stocks, StockDto>()
                .ReverseMap();


            CreateMap<Stocks, StockUpdateDto>()
                .ReverseMap();


            CreateMap<Stocks, StockListDto>()
                .ForMember(
                    dest => dest.ProductName,
                    opt => opt.MapFrom(src =>
                        src.Products != null
                        ? src.Products.Name
                        : string.Empty)
                )
                .ForMember(
                    dest => dest.IsActive,
                    opt => opt.MapFrom(src =>
                        src.Products != null &&
                        src.Products.IsActive)
                );


            // Table

            CreateMap<Table, TableCreateDto>()
                .ReverseMap();


            CreateMap<Table, TableUpdateDto>()
                .ReverseMap();


            CreateMap<Table, TableListDto>()
                .ReverseMap();
            // 
            CreateMap<Role ,  RoleDto>() .ReverseMap();
            //    userroel
            CreateMap<UserRole, UserRoleDto>()
               .ForMember(
                   dest => dest.UserName,
                   opt => opt.MapFrom(
                       src => src.User.UserName))

               .ForMember(
                   dest => dest.RoleName,
                   opt => opt.MapFrom(
                       src => src.Role.Name));


            CreateMap<UserRoleDto, UserRole>();
        }
    }
}