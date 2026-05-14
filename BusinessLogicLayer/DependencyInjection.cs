using BusinessLogicLayer.Mappers;
using BusinessLogicLayer.Services;
using Microsoft.Extensions.DependencyInjection;
using BusinessLogicLayer.ServiceContract;
using BusinessLogicLayer.Validators;
using FluentValidation;

namespace BusinessLogicLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection services)
        {
            services.AddScoped<IProductsService, ProductService>();
            services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();
            services.AddAutoMapper(typeof(ProductToProductResponseMappingProfile).Assembly);
            return services;
        }
    }
}
