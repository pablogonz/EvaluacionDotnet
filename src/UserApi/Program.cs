using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UserApi.Data;
using UserApi.Middleware;
using UserApi.Repositories;
using UserApi.Services;
using UserApi.Settings;
using UserApi.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection(JwtSettings.SectionName))
    .Validate(settings => settings.Key.Length >= 32, "Jwt:Key debe tener al menos 32 caracteres.")
    .ValidateOnStart();

builder.Services.AddOptions<ValidationSettings>()
    .Bind(builder.Configuration.GetSection(ValidationSettings.SectionName))
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.EmailRegex)
                          && !string.IsNullOrWhiteSpace(settings.PasswordRegex),
        "Debe configurar ValidationRules:EmailRegex y ValidationRules:PasswordRegex.")
    .ValidateOnStart();

builder.Services.AddOptions<ExternalApiSettings>()
    .Bind(builder.Configuration.GetSection(ExternalApiSettings.SectionName))
    .Validate(settings => Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out _),
        "ExternalApis:BaseUrl debe ser una URL válida.")
    .ValidateOnStart();

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("UserApiDb"));
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateUserRequestValidator>();
builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPostService, PostService>();

builder.Services.AddHttpClient<IJsonPlaceholderClient, JsonPlaceholderClient>((serviceProvider, client) =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<ExternalApiSettings>>().Value;
    client.BaseAddress = new Uri(settings.BaseUrl);
    client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
});

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
                  ?? throw new InvalidOperationException("Falta la sección 'Jwt' en appsettings.json.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers(options =>
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
