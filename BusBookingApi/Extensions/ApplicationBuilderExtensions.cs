using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using FluentValidation;
using Application.Business;
using Application.Mappings;
using Application.Validators;
using Infrastructure.Extensions;

namespace API.Extensions;

public static class ApplicationBuilderExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register AutoMapper
        services.AddAutoMapper(typeof(AutoMapperProfile));

        // Register Validators
        services.AddValidatorsFromAssemblyContaining<CreateBookingValidator>();

        // Register Business Layer Services
        services.AddScoped<BookingBusiness>();
        services.AddScoped<EmailBusiness>();

        return services;
    }

    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        app.UseMiddleware<API.Middleware.GlobalExceptionMiddleware>();
        return app;
    }
}
