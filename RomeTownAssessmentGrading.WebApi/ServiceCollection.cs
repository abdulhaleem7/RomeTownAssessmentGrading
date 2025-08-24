using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using RomeTownAssessmentGrading.BusinessLogic.Services.Implementations;
using RomeTownAssessmentGrading.BusinessLogic.Services.Interfaces;
using RomeTownAssessmentGrading.Infrastructure.MockData;
using System.Reflection;

namespace RomeTownAssessmentGrading.WebApi
{
    public static class ServiceCollection
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IEmailService, EmailService>()
                    .AddScoped<IScoringService, ScoringService>()
                    .AddScoped<IAdminService, AdminService>()
                .AddHttpClient();
            return services;
        }
        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase("MockDb");
            });
            return services;
        }

        public static IServiceCollection RegisterSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Assesment", Version = "v1" });
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });
            return services;
        }

    }
}
