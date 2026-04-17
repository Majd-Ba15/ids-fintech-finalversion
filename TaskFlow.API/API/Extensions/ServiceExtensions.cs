using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TaskFlow.API.Application.Interfaces.Repositories;
using TaskFlow.API.Application.Interfaces.Services;
using TaskFlow.API.Application.Services;
using TaskFlow.API.Infrastructure.Data;
using TaskFlow.API.Infrastructure.Repositories;
using TaskFlow.API.Infrastructure.Services;

namespace TaskFlow.API.API.Extensions
{
    public static class ServiceExtensions
    {
        // ── Database ──────────────────────────────────────────────────────
        public static IServiceCollection AddDatabase(
            this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(config.GetConnectionString("DefaultConnection"),
                    sql => sql.EnableRetryOnFailure(3)));
            return services;
        }

        // ── JWT Authentication ────────────────────────────────────────────
        public static IServiceCollection AddJwtAuth(
            this IServiceCollection services, IConfiguration config)
        {
            var key = Encoding.UTF8.GetBytes(config["Jwt:Secret"]!);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(opt =>
                {
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer           = true,
                        ValidateAudience         = true,
                        ValidateLifetime         = true,
                        ValidateIssuerSigningKey  = true,
                        ValidIssuer              = config["Jwt:Issuer"],
                        ValidAudience            = config["Jwt:Audience"],
                        IssuerSigningKey         = new SymmetricSecurityKey(key),
                        ClockSkew                = TimeSpan.Zero
                    };

                    opt.Events = new JwtBearerEvents
                    {
                        OnChallenge = ctx =>
                        {
                            ctx.HandleResponse();
                            ctx.Response.StatusCode  = 401;
                            ctx.Response.ContentType = "application/json";
                            return ctx.Response.WriteAsync(
                                "{\"success\":false,\"message\":\"Unauthorized. Please log in.\"}");
                        },
                        OnForbidden = ctx =>
                        {
                            ctx.Response.StatusCode  = 403;
                            ctx.Response.ContentType = "application/json";
                            return ctx.Response.WriteAsync(
                                "{\"success\":false,\"message\":\"Forbidden. Insufficient permissions.\"}");
                        }
                    };
                });

            services.AddAuthorization();
            return services;
        }

        // ── CORS ──────────────────────────────────────────────────────────
        public static IServiceCollection AddCorsPolicy(
            this IServiceCollection services, IConfiguration config)
        {
            var origins = config.GetSection("AllowedOrigins").Get<string[]>()
                ?? new[] { "http://localhost:5173" };

            services.AddCors(opt =>
                opt.AddPolicy("TaskFlowCors", policy =>
                    policy.WithOrigins(origins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials()));
            return services;
        }

        // ── Swagger ───────────────────────────────────────────────────────
        public static IServiceCollection AddSwaggerDocs(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title       = "TaskFlow API",
                    Version     = "v1",
                    Description = "Team Workload & Task Tracking REST API"
                });

                // JWT auth in Swagger UI
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name         = "Authorization",
                    Type         = SecuritySchemeType.Http,
                    Scheme       = "Bearer",
                    BearerFormat = "JWT",
                    In           = ParameterLocation.Header,
                    Description  = "Enter: Bearer {your-token}"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id   = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
            return services;
        }

        // ── Repositories ──────────────────────────────────────────────────
        public static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository,           UserRepository>();
            services.AddScoped<ITeamRepository,           TeamRepository>();
            services.AddScoped<ITaskRepository,           TaskRepository>();
            services.AddScoped<IChangeRequestRepository,  ChangeRequestRepository>();
            services.AddScoped<ISystemSettingsRepository, SystemSettingsRepository>();
            return services;
        }

        // ── Application Services ──────────────────────────────────────────
        public static IServiceCollection AddAppServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthService,           AuthService>();
            services.AddScoped<IUserService,           UserService>();
            services.AddScoped<ITeamService,           TeamService>();
            services.AddScoped<ITaskService,           TaskService>();
            services.AddScoped<IChangeRequestService,  ChangeRequestService>();
            services.AddScoped<IDashboardService,      DashboardService>();
            services.AddScoped<ISystemSettingsService, SystemSettingsService>();
            services.AddScoped<IJwtService,            JwtService>();
            services.AddScoped<IEmailService,          EmailService>();
            return services;
        }
    }
}
