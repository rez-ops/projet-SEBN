using HajSebn.Repositories.IRepositories;
using HajSebn.Repositories;
using HajSebn.Services.IServices;
using HajSebn.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using HajSebn.FormationModels;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
// Ajoutez cette ligne juste après builder.Services.AddControllers();
builder.Services.AddDbContext<FormationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
//builder.Services.AddControllers();
// Dans Program.cs (.NET 6+)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "HajSebn Formation API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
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
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Configuration JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

if (string.IsNullOrEmpty(secretKey))
{
    throw new InvalidOperationException("JWT SecretKey is not configured in appsettings.json");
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero
        };

        // Permettre de lire le token depuis les cookies également
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Cookies["AuthToken"];
                if (!string.IsNullOrEmpty(token))
                {
                    context.Token = token;
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200") // URL de votre frontend
                   .AllowAnyHeader()
                   .AllowAnyMethod()
                   .AllowCredentials(); // Important pour les cookies
        });
});

// Add repositories
builder.Services.AddScoped<IFormateurRepository, FormateurRepository>();
builder.Services.AddScoped<INiveauRepository, NiveauRepository>();
builder.Services.AddScoped<IOperateurRepository, OperateurRepository>();
builder.Services.AddScoped<IPreuveFormationRepository, PreuveFormationRepository>();
builder.Services.AddScoped<IPreuveOperateurRepository, PreuveOperateurRepository>();
builder.Services.AddScoped<IShiftRepository, ShiftRepository>();
builder.Services.AddScoped<IThemeFormationRepository, ThemeFormationRepository>();
builder.Services.AddScoped<IZoneRepository, ZoneRepository>();

// Add services
builder.Services.AddScoped<IFormateurService, FormateurService>();
builder.Services.AddScoped<INiveauService, NiveauService>();
builder.Services.AddScoped<IOperateurService, OperateurService>();
builder.Services.AddScoped<IPreuveFormationService, PreuveFormationService>();
builder.Services.AddScoped<IPreuveOperateurService, PreuveOperateurService>();
builder.Services.AddScoped<IShiftService, ShiftService>();
builder.Services.AddScoped<IThemeFormationService, ThemeFormationService>();
builder.Services.AddScoped<IZoneService, ZoneService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HajSebn Formation API v1");
    });
}

app.UseHttpsRedirection();

// L'ordre EST CRUCIAL : CORS -> Authentication -> Authorization
app.UseCors("AllowFrontend"); // Doit être avant UseAuthentication

app.UseAuthentication(); // Doit être avant UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();