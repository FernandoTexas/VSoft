using API.Domain.Entities;
using API.Messaging;
using API.Notifications;
using Application.Mappings;
using Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Application;
using Infrastructure.Messaging.Publisher;
using Infrastructure.Messaging.Consumers;
using Infrastructure.Messaging.Notifications;
using Application.Interfaces.Services;
using Application.Services;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var cfg = builder.Configuration;
builder.Configuration.AddEnvironmentVariables();

// 2.1) Bind das opções de JWT (lê "Jwt" do appsettings e/ou env vars Jwt__*)
services.Configure<JwtOptions>(cfg.GetSection("Jwt"));
services.AddScoped<JwtTokenService>();

// EF Core
services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(cfg.GetConnectionString("Default")));

// Identity
services.AddIdentityCore<AppUser>(opts =>
{
    opts.Password.RequireDigit = false;
    opts.Password.RequiredLength = 6;
    opts.Password.RequireLowercase = false;
    opts.Password.RequireUppercase = false;
    opts.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<AppDbContext>()
.AddSignInManager();

string ReadJwtKey()
{
    // Prioriza env var (Docker), depois appsettings ,fallback
    var chave = cfg["Jwt:Key"];
    if (string.IsNullOrWhiteSpace(chave))
        chave = Environment.GetEnvironmentVariable("Jwt__Key");
    return string.IsNullOrWhiteSpace(chave) ? "chavetesteVsoft" : chave;
}

services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var key = ReadJwtKey();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = cfg["Jwt:Issuer"],
            ValidAudience = cfg["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/tasks"))
                    context.Token = accessToken;
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());


builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
// CORS
services.AddCors(policy =>
{
    policy.AddDefaultPolicy(p =>
        p.WithOrigins("http://localhost:4200")
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials());
});

services.AddAuthorization();
services.AddSignalR();

// RabbitMQ
services.Configure<RabbitMqOptions>(cfg.GetSection("RabbitMq"));
services.AddSingleton<TaskEventPublisher>();
services.AddHostedService<TaskEventConsumer>();

// Controllers + Swagger
services.AddControllers();
services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "VSoft API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Insira o token JWT no formato: Bearer {seu_token}",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                In = ParameterLocation.Header
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();
builder.Services.AddSingleton<TaskAssignedNotificationHandler>();
builder.Services.AddSingleton<ITaskEventPublisher, TaskEventPublisher>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/swagger");
        return;
    }
    await next();
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<TaskHub>("/hubs/tasks");

// Migrate + Seed (com retry)
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    for (var i = 0; i < 15; i++)
    {
        try { await db.Database.MigrateAsync(); break; }
        catch { await Task.Delay(2000); }
    }
    await Seed.EnsureSeedAsync(app.Services);
}

await app.RunAsync();
