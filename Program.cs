using EnglishSandbox.Models;
using EnglishSandbox.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("EnglishSandboxContext")
    ?? throw new InvalidOperationException("Строка подключения EnglishSandboxContext не найдена.");

builder.Services.AddDbContext<EnglishSandboxContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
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

var app = builder.Build();

// Configure the HTTP request pipeline.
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
    var context = scope.ServiceProvider.GetRequiredService<EnglishSandboxContext>();
    if (app.Environment.IsDevelopment())
    {
        CreateInitialAdmin(context, scope.ServiceProvider);
    }

    if (!context.Competencies.Any())
    {
        context.Competencies.Add(new Competency("Техническая лексика"));
        context.SaveChanges();
    }

}

app.Run();

static void CreateInitialAdmin(
    EnglishSandboxContext context,
    IServiceProvider services)
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var configuredLogin = configuration["BootstrapAdmin:Login"];
    var password = configuration["BootstrapAdmin:Password"];

    if (configuredLogin is null && password is null)
    {
        return;
    }

    if (context.Users.Any(user => user.Role == UserRole.Admin))
    {
        return;
    }

    if (string.IsNullOrWhiteSpace(configuredLogin) ||
        string.IsNullOrWhiteSpace(password) ||
        password.Length < 15 ||
        password.Length > 128)
    {
        throw new InvalidOperationException(
            "Укажи логин администратора и пароль длиной от 15 до 128 символов.");
    }

    var login = configuredLogin.Trim().ToLowerInvariant();

    if (login.Length > 450)
    {
        throw new InvalidOperationException(
            "Логин администратора не должен быть длиннее 450 символов.");
    }

    if (context.Users.Any(user => user.Login == login))
    {
        throw new InvalidOperationException(
            "Логин администратора уже занят. Выбери другой в User Secrets.");
    }

    var admin = new User(0, "Administrator", UserRole.Admin);
    var passwordHasher = services.GetRequiredService<IPasswordHasher<User>>();
    var passwordHash = passwordHasher.HashPassword(admin, password);

    admin.SetCredentials(login, passwordHash);
    context.Users.Add(admin);
    context.SaveChanges();
}
