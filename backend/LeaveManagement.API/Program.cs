using LeaveManagement.API.Data;
using LeaveManagement.API.Models;
using LeaveManagement.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// -------------------- Controllers --------------------
builder.Services.AddControllers()
    .AddJsonOptions(opt => opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// -------------------- Swagger --------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Leave Management API",
        Version = "v1",
        Description = "API pour la gestion des congés"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowAngularApp", policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!";

builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "LeaveManagementAPI",
        ValidAudience = jwtSettings["Audience"] ?? "LeaveManagementClient",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
    await SeedDataAsync(context);
}

app.Run();

async Task SeedDataAsync(ApplicationDbContext context)
{
    var passwordHasher = new PasswordHasher<User>();

    if (!await context.Users.AnyAsync(u => u.Email == "admin@example.com"))
    {
        var admin = new User
        {
            Email = "admin@example.com",
            FirstName = "Admin",
            LastName = "System",
            Role = UserRole.ADMIN,
            CreatedAt = DateTime.UtcNow
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, "admin123");
        context.Users.Add(admin);
    }

    if (!await context.Employees.AnyAsync(e => e.Email == "employee@example.com"))
    {
        var emp = new Employee
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "employee@example.com",
            Department = "IT",
            Position = "Développeur",
            HireDate = DateTime.UtcNow,
            TotalLeaveDays = 25,
            RemainingLeaveDays = 25,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
        context.Employees.Add(emp);
        await context.SaveChangesAsync(); 

        var userEmp = new User
        {
            Email = emp.Email,
            FirstName = emp.FirstName,
            LastName = emp.LastName,
            Role = UserRole.EMPLOYEE,
            EmployeeId = emp.Id,
            CreatedAt = DateTime.UtcNow
        };
        userEmp.PasswordHash = passwordHasher.HashPassword(userEmp, "employee123");
        context.Users.Add(userEmp);
    }

    await context.SaveChangesAsync();
}

public partial class Program { }
