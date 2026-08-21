using EventParkingReservation.BackgroundServices;
using EventParkingReservation.Configuration;
using EventParkingReservation.Data;
using EventParkingReservation.Mapping;
using EventParkingReservation.Middleware;
using EventParkingReservation.Repositories.Implementations;
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Services.Implementations;
using EventParkingReservation.Services.Interfaces;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);


// =====================================================
// DATABASE
// =====================================================

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});


// =====================================================
// CONTROLLERS + JSON
// =====================================================

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });


// =====================================================
// SWAGGER
// =====================================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerDocumentation();


// =====================================================
// JWT AUTHENTICATION
// =====================================================

var jwtSection =
    builder.Configuration.GetSection("Jwt");

var jwtKey =
    jwtSection["Key"]
    ?? throw new InvalidOperationException(
        "Jwt:Key is missing.");

var jwtIssuer =
    jwtSection["Issuer"]
    ?? throw new InvalidOperationException(
        "Jwt:Issuer is missing.");

var jwtAudience =
    jwtSection["Audience"]
    ?? throw new InvalidOperationException(
        "Jwt:Audience is missing.");


builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;

        // Local development / Swagger testing
        options.RequireHttpsMetadata = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,

                ValidateAudience = true,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,

                ValidAudience = jwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    });


// =====================================================
// AUTHORIZATION
// =====================================================

builder.Services.AddAuthorization();


// =====================================================
// AUTOMAPPER
// Fixes IMapper runtime error
// =====================================================

builder.Services.AddAutoMapper(
    typeof(MappingProfile));


// =====================================================
// REPOSITORIES
// =====================================================

builder.Services.AddScoped
    <IAuthRepository, AuthRepository>();

builder.Services.AddScoped
    <ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped
    <IVenueRepository, VenueRepository>();

builder.Services.AddScoped
    <ICategoryRepository, CategoryRepository>();

builder.Services.AddScoped
    <IEventRepository, EventRepository>();

builder.Services.AddScoped
    <ISeatRepository, SeatRepository>();

builder.Services.AddScoped
    <IParkingSlotRepository, ParkingSlotRepository>();

builder.Services.AddScoped
    <IBookingRepository, BookingRepository>();

builder.Services.AddScoped
    <IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped
    <INotificationRepository, NotificationRepository>();


// =====================================================
// SERVICES
// =====================================================

builder.Services.AddScoped
    <IAuthService, AuthService>();

builder.Services.AddScoped
    <ICustomerService, CustomerService>();

builder.Services.AddScoped
    <IVenueService, VenueService>();

builder.Services.AddScoped
    <ICategoryService, CategoryService>();

builder.Services.AddScoped
    <IEventService, EventService>();

builder.Services.AddScoped
    <ISeatService, SeatService>();

builder.Services.AddScoped
    <IParkingSlotService, ParkingSlotService>();

builder.Services.AddScoped
    <IBookingService, BookingService>();

builder.Services.AddScoped
    <IPaymentService, PaymentService>();

builder.Services.AddScoped
    <INotificationService, NotificationService>();


// =====================================================
// DASHBOARD SERVICE
// This was missing in the original ZIP
// =====================================================

builder.Services.AddScoped
    <IDashboardService, DashboardService>();


// =====================================================
// BOOKING EXPIRY BACKGROUND SERVICE
// BRD: Pending bookings must expire automatically
// =====================================================

builder.Services.AddHostedService
    <BookingExpiryService>();


// =====================================================
// BUILD APPLICATION
// =====================================================

var app = builder.Build();


// =====================================================
// DATABASE MIGRATION + ADMIN SEED
// =====================================================

await DbInitializer.SeedAsync(app);


// =====================================================
// SWAGGER
// =====================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Event Parking Reservation API v1");
    });
}


// =====================================================
// GLOBAL EXCEPTION HANDLER
// =====================================================

app.UseGlobalExceptionHandler();


// =====================================================
// HTTPS
// =====================================================

app.UseHttpsRedirection();


// =====================================================
// AUTHENTICATION + AUTHORIZATION
// Order is important
// =====================================================

app.UseAuthentication();

app.UseAuthorization();


// =====================================================
// CONTROLLERS
// =====================================================

app.MapControllers();


// =====================================================
// RUN
// =====================================================

app.Run();