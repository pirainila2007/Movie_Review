using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Movie_Review_API.Services;
using MovieReviewAPI.Data;
using MovieReviewAPI.Mappings;
using MovieReviewAPI.Middleware;
using MovieReviewAPI.Repositories;
using MovieReviewAPI.Repositories.Interfaces;
using MovieReviewAPI.Services;
using MovieReviewAPI.Services.Interfaces;
using MovieReviewAPI.Validators;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// ===========================
// DATABASE
// ===========================

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});


// ===========================
// CONTROLLERS
// ===========================

builder.Services.AddControllers()
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler =
    System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});


// ===========================
// CORS
// ===========================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


// ===========================
// JWT AUTHENTICATION
// ===========================

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer =
                builder.Configuration["Jwt:Issuer"],

            ValidAudience =
                builder.Configuration["Jwt:Audience"],

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]!
                    )
                )
        };
});


// ===========================
// DEPENDENCY INJECTION
// ===========================

// Movie
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();

// Review
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReviewService, ReviewService>();

// User
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

// Rating
builder.Services.AddScoped<IRatingRepository, RatingRepository>();
builder.Services.AddScoped<IRatingService, RatingService>();

// Auth
builder.Services.AddScoped<IAuthService, AuthService>();


// ===========================
// AUTOMAPPER
// ===========================

builder.Services.AddAutoMapper(typeof(MappingProfile));


// ===========================
// FLUENT VALIDATION
// ===========================

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddValidatorsFromAssemblyContaining<MovieCreateDtoValidator>();


// ===========================
// SWAGGER + JWT
// ===========================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",
    new OpenApiSecurityScheme
    {
        Name = "Authorization",

        Type = SecuritySchemeType.Http,

        Scheme = "Bearer",

        BearerFormat = "JWT",

        In = ParameterLocation.Header,

        Description =
        "Enter JWT Token: Bearer {token}"
    });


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

                        Id = "Bearer"
                    }
                },

                Array.Empty<string>()
            }
        });
});


var app = builder.Build();


// ===========================
// DATABASE MIGRATION + ADMIN SEED
// ===========================

using (var scope = app.Services.CreateScope())
{
    var db =
        scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    db.Database.Migrate();


    if (!db.Users.Any(x => x.Role == "Admin"))
    {
        db.Users.Add(
            new Movie_Review_API.Models.User
            {
                FullName = "Admin",

                Email = "admin@movieapi.com",

                PasswordHash =
                    BCrypt.Net.BCrypt
                    .HashPassword("Admin@123"),

                Role = "Admin"
            });

        db.SaveChanges();
    }
}


// ===========================
// MIDDLEWARE
// ===========================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}


app.UseHttpsRedirection();


app.UseCors("AllowFrontend");


app.UseMiddleware<ExceptionMiddleware>();


app.UseAuthentication();


app.UseAuthorization();


app.MapControllers();


app.Run();