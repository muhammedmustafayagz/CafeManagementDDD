using Application.InterfacesServices;
using Application.Services;
using Domain.InterfacesRepository;
using Infrastructure.Repositories;
using Infrastructure.UnitOfWorks;
using AutoMapper;

namespace CafeManagementDDD.Extension
{
    public static class ServiceExtension
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IExpenseService, ExpenseService>();
            services.AddScoped<IOrderDetailsService, OrderDetailsService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IProductCategoryService, ProductCategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IRecipesService, RecipesService>();
            services.AddScoped<IReservationService, ReservationService>();
            services.AddScoped<IStockService, StockService>();
            services.AddScoped<ITableService, TableService>();
            services.AddScoped<IAuthenticonService, AuthenticonService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IUserRoleService, UserRoleService>();    
            services.AddAutoMapper(_ => { }, typeof(Application.Mapping.MappingProfile).Assembly);


        }
    }
}
