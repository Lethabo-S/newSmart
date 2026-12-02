using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using DelvinsmartWebAPI.Attachments;
using DelvinsmartWebAPI.Authentication;
using DelvinsmartWebAPI.Notification;
using DelvinsmartWebAPI.Repositories;
using DelvinsmartWebAPI.Swagger;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System.Threading.RateLimiting;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace DelvinsmartWebAPI;

public class Startup
{
    public IConfiguration Configuration { get; }

    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        // 1. Register Repositories
        services.AddTransient<IApprovalsRepository, ApprovalsRepository>();
        services.AddTransient<ISystemRepository, SystemRepository>();
        services.AddTransient<IInfrastructureRepository, InfrastructureRepository>();
        services.AddTransient<IDocumentStoreManager, DocumentStoreManager>();
        services.AddTransient<ITransactionsRepository, TransactionsRepository>();
        services.AddTransient<IStockRepository, StockRepository>();
        services.AddTransient<IOrganizationRepository, OrganizationRepository>();

        // 2. Authentication & Authorization
        JwtOptions jwtOptions = JwtOptions.FromConfiguration(Configuration);
        services.AddSingleton(jwtOptions);
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "Bearer";
            options.DefaultChallengeScheme = "Bearer";
        }).AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidAudience = jwtOptions.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                ClockSkew = TimeSpan.FromMinutes(1)
            };
        });

        services.AddAuthorization(options =>
        {
            options.AddPolicy("OrgId",
                policy => policy.RequireClaim("OrgId"));

            options.AddPolicy("PayrollId",
                policy => policy.RequireClaim("PayrollId"));

            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireClaim("ShortName")
                .Build();
        });

        services.AddSingleton<DelvinsmartWebAPI.Authentication.IJwtAuth, DelvinsmartWebAPI.Authentication.Auth>();
        services.AddSingleton<DelvinsmartWebAPI.Notification.IJwtAuth>(new DelvinsmartWebAPI.Notification.Auth(jwtOptions));

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));
        });

        // 3. Controllers & JSON Serialization (Combined into one call)
        services.AddControllers().AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.Converters.Add(new StringEnumConverter
            {
                NamingStrategy = new CamelCaseNamingStrategy()
            });
        });

        // 4. Swagger Configuration
        Version version = Assembly.GetEntryAssembly()?.GetName().Version;
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Version = "v1",
                Title = "RIB - Delvinsmart API",
                Description = $"RIB - Delvinsmart API to share data with third party applications <br/> <b>Version {version}</b>",
                Contact = new OpenApiContact
                {
                    Name = "RIB - Delvinsmart Support",
                    Url = new Uri("http://www.delvinsmart.co.za/support/")
                }
            });

            c.DocumentFilter<SwaggerDocumentFilter>(Array.Empty<object>());

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. <br/>\r\nEnter 'Bearer' [space] and then your token in the text input below. <br/>\r\nExample: Bearer 12345abcdef",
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
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
                        Scheme = "oauth2",
                        Name = "Bearer",
                        In = ParameterLocation.Header
                    },
                    new List<string>()
                }
            });

            // Safely include XML comments only if the file exists
            string filePath = Path.Combine(AppContext.BaseDirectory, "Swagger", "MethodComments.xml");
            if (File.Exists(filePath))
            {
                c.IncludeXmlComments(filePath);
            }
        });

        services.AddSwaggerGenNewtonsoftSupport();

        // 5. CORS Configuration
        string[] allowedOrigins = Configuration.GetSection("Cors:AllowedOrigins")
            .GetChildren()
            .Select(section => section.Value)
            .Where(origin => !string.IsNullOrWhiteSpace(origin))
            .Select(origin => origin!)
            .ToArray();
        services.AddCors(options =>
        {
            options.AddPolicy("ConfiguredOrigins", builder =>
            {
                if (allowedOrigins.Length == 0)
                {
                    builder.SetIsOriginAllowed(_ => false);
                    return;
                }

                builder.WithOrigins(allowedOrigins).AllowAnyMethod().AllowAnyHeader();
            });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseCors("ConfiguredOrigins");
        app.UseStaticFiles();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            // Safer for production: hides detailed stack traces from end users
            app.UseExceptionHandler("/Error");
        }

        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            // Use absolute paths for reliability in both dev and prod
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "DelvinsmartWebAPI v1");
            c.DocExpansion(DocExpansion.None);
            c.DefaultModelsExpandDepth(-1);
            c.EnableFilter();
            c.InjectStylesheet("/assets/css/global.css");
        });

        app.UseRouting();
        app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}