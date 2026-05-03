using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ReservationSystem.Core.Interfaces;
using ReservationSystem.Infrastructure.Data;
using ReservationSystem.Infrastructure.UnitOfWork;
using ReservationSystem.Core.Validators;
using ReservationSystem.Core.Services;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ReservationSystem.Core.Entities;

var builder = WebApplication.CreateBuilder(args);

#region Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
#endregion

#region Unit Of Work Service
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
#endregion

#region Validation Service
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateReservationValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterUserValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginDtoValidator>();
#endregion

#region Mapping Service
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
#endregion

builder.Services.AddScoped<IReservationService, ReservationService>();

#region Auth Config
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

builder.Services.AddAuthorization();
#endregion

builder.Services.AddScoped<IAuthService>(sp =>
{
    var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
    var configuration = sp.GetRequiredService<IConfiguration>();
    var jwtKey = configuration["Jwt:Key"];
    return new AuthService(unitOfWork, jwtKey);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});
var app = builder.Build();

app.UseCors("AllowAll");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Roles.Any())
    {
        db.Roles.Add(new Role { Name = "User", CanReserve = true });
        db.SaveChanges();
    }
}

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Optional: root test endpoint
app.MapGet("/", () => "Reservation System API is running.");

app.Run();
