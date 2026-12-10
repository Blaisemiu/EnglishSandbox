using EnglishSandbox.Data;
using EnglishSandbox.Models;
using EnglishSandbox.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace EnglishSandbox
{
    public static class Startup
    {
        public static void ConfigureServices(WebApplicationBuilder builder)
        {
            var connectionString = builder.Configuration.GetConnectionString("EnglishSandboxContext")
                ?? throw new InvalidOperationException("Строка подключения EnglishSandboxContext не найдена.");

            builder.Services.AddDbContext<EnglishSandboxContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddScoped<ExerciseService>();
            builder.Services.AddScoped<ReportService>();
            builder.Services.AddScoped<CompetencyService>();
            builder.Services.AddScoped<UserService>();
            builder.Services.AddControllers();

            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Components ??= new OpenApiComponents();
                    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

                    document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT"
                    };

                    return Task.CompletedTask;
                });

                options.AddOperationTransformer((operation, context, cancellationToken) =>
                {
                    var attributes = context.Description.ActionDescriptor.EndpointMetadata;
                    bool requiresAuthorization = attributes.OfType<IAuthorizeData>().Any();
                    bool allowsAnonymous = attributes.OfType<IAllowAnonymous>().Any();

                    if (requiresAuthorization && !allowsAnonymous)
                    {
                        operation.Security ??= [];
                        operation.Security.Add(new OpenApiSecurityRequirement
                        {
                            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
                        });
                    }

                    return Task.CompletedTask;
                });
            });

            builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

            var signingKey = builder.Configuration["Jwt:SigningKey"]
                ?? throw new InvalidOperationException("Добавь Jwt:SigningKey в User Secrets.");

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Convert.FromBase64String(signingKey)),
                        RoleClaimType = "role"
                    };
                });

            builder.Services.AddAuthorization();
        }

        public static void Configure(WebApplication app)
        {
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json", "EnglishSandbox v1");
                });
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                if (app.Environment.IsDevelopment())
                {
                    var userService = scope.ServiceProvider.GetRequiredService<UserService>();
                    userService.EnsureInitialAdmin(
                        app.Configuration["BootstrapAdmin:Login"],
                        app.Configuration["BootstrapAdmin:Password"]);
                }

                var competencyService = scope.ServiceProvider.GetRequiredService<CompetencyService>();
                competencyService.EnsureDefaultCompetency();
            }
        }
    
    }
}
