using AutoMapper;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Services;
using OnlineShop.Application.Services.Mapping;
using OnlineShop.Infrastructure.EntityFramework;
using OnlineShop.WebHost.Extensions;
using OnlineShop.WebHost.Mapping;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "OnlineShop Order API", Version = "v1" });
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplicationServices();

// Профили маппинга: сущности домена в модели (Application) и модели в ответы API (Presentation)
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<ApplicationProfile>();
    cfg.AddProfile<PresentationProfile>();
});

// Проверка входных запросов (FluentValidation): при ошибке автоматически возвращается 400
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddFluentValidationAutoValidation();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OnlineShopDbContext>();

    // Если миграции созданы (dotnet ef migrations add InitialCreate), применяем их,
    // иначе создаём таблицы по модели, чтобы проект запускался сразу.
    if (db.Database.GetMigrations().Any())
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthorization();
app.MapControllers();

app.Run();
