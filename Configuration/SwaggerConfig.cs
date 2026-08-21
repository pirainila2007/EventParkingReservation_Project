using Microsoft.OpenApi.Models;

namespace EventParkingReservation.Configuration
{
    public static class SwaggerConfig
    {
        public static IServiceCollection AddSwaggerDocumentation(
            this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc(
                    "v1",
                    new OpenApiInfo
                    {
                        Title = "Event Parking Reservation API",
                        Version = "v1",
                        Description = "Event Parking Reservation System API"
                    });


                // =============================================
                // JWT BEARER AUTHENTICATION
                // =============================================

                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name =
                            "Authorization",

                        Type =
                            SecuritySchemeType.Http,

                        Scheme =
                            "bearer",

                        BearerFormat =
                            "JWT",

                        In =
                            ParameterLocation.Header,

                        Description =
                            "Paste the JWT token only. " +
                            "Swagger will automatically add the Bearer prefix."
                    });


                // =============================================
                // APPLY JWT TO SWAGGER ENDPOINTS
                // =============================================

                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference =
                                    new OpenApiReference
                                    {
                                        Type =
                                            ReferenceType.SecurityScheme,

                                        Id =
                                            "Bearer"
                                    }
                            },

                            Array.Empty<string>()
                        }
                    });
            });


            return services;
        }
    }
}