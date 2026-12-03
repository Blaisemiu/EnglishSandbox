using EnglishSandbox.Models;
using EnglishSandbox.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("EnglishSandboxContext")
    ?? throw new InvalidOperationException("Строка подключения EnglishSandboxContext не найдена.");

builder.Services.AddDbContext<EnglishSandboxContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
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

    if (!context.Competencies.Any())
    {
        context.Competencies.Add(new Competency("Техническая лексика"));
        context.SaveChanges();
    }

    if (app.Environment.IsDevelopment())
    {


        int competencyId = context.Competencies
            .OrderBy(item => item.Id)
            .Select(item => item.Id)
            .First();

        var ex = new Exercise(0, "The sensor measures ____ in the pipe.",
            competencyId, ExerciseType.GapFill);
        ex.SetCorrectAnswer("pressure");

        var matchingExercise = new Exercise(0, "Match each term with its definition.",
            competencyId, ExerciseType.Matching);
        matchingExercise.AddMatchingPair("pump", "a device that moves liquid");
        matchingExercise.AddMatchingPair("valve", "a device that controls flow");

        var scenarioExercise = new Exercise(0, "Which reply says that the pressure is rising?",
            competencyId, ExerciseType.Scenario);
        scenarioExercise.AddScenarioOption(1, "The pressure is rising.");
        scenarioExercise.AddScenarioOption(2, "The pressure is falling.");
        scenarioExercise.SetCorrectScenarioOption(1);

        context.Exercises.AddRange(ex, matchingExercise, scenarioExercise);
        context.SaveChanges();
    }
}

app.Run();
