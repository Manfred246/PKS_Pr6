using BlazorServer.Data;
using BlazorShared;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.UseHttpsRedirection();
app.UseBlazorFrameworkFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();

    if (!await dbContext.Products.AnyAsync())
    {
        dbContext.Products.AddRange(
            new Product
            {
                Name = "Ноутбук для работы",
                Description = "15-дюймовый ноутбук с SSD и 16 ГБ оперативной памяти",
                Price = 74990,
                Stock = 8
            },
            new Product
            {
                Name = "Беспроводная мышь",
                Description = "Компактная мышь с USB-C зарядкой",
                Price = 2490,
                Stock = 42
            },
            new Product
            {
                Name = "Монитор 27 дюймов",
                Description = "IPS-матрица, QHD, частота 100 Гц",
                Price = 22990,
                Stock = 14
            });

        await dbContext.SaveChangesAsync();
    }
}

app.Run();
