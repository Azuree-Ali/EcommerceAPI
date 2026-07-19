using Ecommerce529.API.JwtFeatures;
using Ecommerce529.API.Repositories;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace Ecommerce529.API
{
    public static class DependencyInjection
    {
        public static void RegisterConfig(this IServiceCollection services)
        {
            services.AddScoped<IRepository<Models.Product>, Repository<Models.Product>>();
            services.AddScoped<IRepository<Category>, Repository<Category>>();
            services.AddScoped<IRepository<ApplicationUserOtp>, Repository<ApplicationUserOtp>>();
            services.AddScoped<IRepository<Brand>, Repository<Brand>>();
            services.AddScoped<IRepository<Order>, Repository<Order>>();
            services.AddScoped<IRepository<Review>, Repository<Review>>();
            services.AddScoped<IRepository<OrderItem>, Repository<OrderItem>>();
            services.AddScoped<IRepository<Cart>, Repository<Cart>>();
            services.AddScoped<IRepository<Promotion>, Repository<Promotion>>();
            services.AddScoped<IProductColorRepository, ProductColorRepository>();
            services.AddScoped<IJwtHandler, JwtHandler>();
            services.AddScoped<IFileHandler, FileHandler>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IProductSubImageRepository, ProductSubImageRepository>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<IDbInitializer, DbInitializer>();
        }
    }
}
