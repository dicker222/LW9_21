using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using task6.Data;
using task6.Repositories;
using task6.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. Контролери та Swagger
// ==========================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Налаштування Swagger (кнопка "Authorize")
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Введіть токен у форматі: Bearer ваш_токен",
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
            new List<string>()
        }
    });
});

// ==========================================
// 2. Реєстрація Сервісів (Dependency Injection)
// ==========================================

// База даних (Singleton - один на весь додаток)
builder.Services.AddSingleton<MongoDBClient>();

// --- Група Auth (Task 6) ---
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<JwtService>();

// --- Група Recipes (Task 4) ---
builder.Services.AddScoped<RecipeRepository>();
builder.Services.AddScoped<RecipeService>();

// --- Група Categories (New) ---
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<CategoryService>();

// --- Група Comments (New) ---
builder.Services.AddScoped<CommentRepository>();
builder.Services.AddScoped<CommentService>();


// ==========================================
// 3. Налаштування JWT (Автентифікація)
// ==========================================
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)),
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

// ==========================================
// 4. Пайплайн (Запуск)
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Порядок важливий! Спочатку перевіряємо ХТО (AuthN), потім ЩО МОЖНА (AuthZ)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();