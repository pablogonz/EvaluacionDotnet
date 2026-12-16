using UserApi.Middleware;
using UserApi.Settings;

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
app.MapControllers();

app.Run();
