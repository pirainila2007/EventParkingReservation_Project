using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

using EventParkingReservation.Data;
using EventParkingReservation.Configuration;

// Repository
using EventParkingReservation.Repositories.Interfaces;
using EventParkingReservation.Repositories.Implementations;

// Service
using EventParkingReservation.Services.Interfaces;
using EventParkingReservation.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);


// ==========================================
// Database
// ==========================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// ==========================================
// Controllers
// ==========================================

builder.Services.AddControllers();


// ==========================================
// Swagger
// ==========================================

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentation();


// ==========================================
// JWT Authentication
// ==========================================

var jwtSettings = builder.Configuration.GetSection("Jwt");

var jwtKey = jwtSettings["Key"]
    ?? throw new Exception("JWT Key is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtSettings["Issuer"],
                ValidAudience = jwtSettings["Audience"],

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey))
            };
    });


// ==========================================
// Authorization
// ==========================================

builder.Services.AddAuthorization();


// ==========================================
// Repository Dependency Injection
// ==========================================

builder.Services.AddScoped<IAuthRepository, AuthRepository>();

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<IVenueRepository, VenueRepository>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

builder.Services.AddScoped<IEventRepository, EventRepository>();

builder.Services.AddScoped<ISeatRepository, SeatRepository>();

builder.Services.AddScoped<IParkingSlotRepository, ParkingSlotRepository>();

builder.Services.AddScoped<IBookingRepository, BookingRepository>();

builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

builder.Services.AddScoped<INotificationRepository, NotificationRepository>();


// ==========================================
// Service Dependency Injection
// ==========================================

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<IVenueService, VenueService>();

builder.Services.AddScoped<ICategoryService, CategoryService>();

builder.Services.AddScoped<IEventService, EventService>();

builder.Services.AddScoped<ISeatService, SeatService>();

builder.Services.AddScoped<IParkingSlotService, ParkingSlotService>();

builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddScoped<INotificationService, NotificationService>();


// ==========================================
// Build
// ==========================================

var app = builder.Build();


// ==========================================
// Swagger
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// ==========================================
// Middleware
// ==========================================

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();