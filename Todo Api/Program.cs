using TodoListApp.Infrastructure.DI;
using TodoListApp.Application;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Todo_Api.Middleware;
using Todo_Api.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
// لایه‌ها
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
// Web API Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddTransient<ExceptionHandlingMiddleware>();

// Authentication (JWT)
var jwtSettings = builder.Configuration.GetSection("Jwt");

// The signing key is a secret: it is not stored in appsettings.json. Provide it with
//   dotnet user-secrets set "Jwt:Key" "<random string of at least 32 characters>"
// or the environment variable Jwt__Key. HS256 needs at least 256 bits of key material.
var jwtKey = jwtSettings["Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "JWT signing key is missing or shorter than 32 bytes. Set 'Jwt:Key' via dotnet user-secrets " +
        "or the 'Jwt__Key' environment variable (see README).");
}
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// HttpContext برای CurrentUserService
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler(); // با AddProblemDetails کار می‌کنه
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();