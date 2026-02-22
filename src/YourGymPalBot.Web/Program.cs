using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using YourGymPalBot.Core.Interfaces;
using YourGymPalBot.Infrastructure.Data;
using YourGymPalBot.Infrastructure.Data.Repositories;
using YourGymPalBot.Infrastructure.Persistence;
using YourGymPalBot.Infrastructure.Services;
using YourGymPalBot.Telegram; // 👈 ВАЖНО: добавляем этот using!

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "YourGymPalBot API",
        Version = "v1",
        Description = "API for YourGymPalBot Telegram fitness assistant"
    });
});

// 1. Регистрируем MemoryCache для DialogManager
builder.Services.AddMemoryCache(options =>
{
    options.SizeLimit = null;  // Без ограничений
    options.CompactionPercentage = 0.1;
    options.ExpirationScanFrequency = TimeSpan.FromMinutes(1);
});

// 2. Регистрируем DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("YourGymPalBotDb"));

// 3. Регистрируем репозитории и сервисы вручную
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IDialogManager, DialogManager>();

// 4. Регистрируем MediatR
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(YourGymPalBot.Application.Features.Users.Commands.CreateUserCommand).Assembly);
});

// 5. 👇👆👌 РЕГИСТРИРУЕМ TELEGRAM СЕРВИСЫ (ЭТО САМОЕ ВАЖНОЕ!)
builder.Services.AddTelegramServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "YourGymPalBot API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();