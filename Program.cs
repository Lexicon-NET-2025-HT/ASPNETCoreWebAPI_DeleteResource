using ASPNETCoreWebAPI_Pagination.Persistance;
using ASPNETCoreWebAPI_Pagination.Services;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registrerar ApplicationDbContext på scoped nivå - innebär att alla komponenter
// delar på samma instans av Context.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
   options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services
    .AddControllers()
    .AddNewtonsoftJson();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<DataSeeder>();

builder.Services.AddAutoMapper(typeof(ProductProfile));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    var productService = scope.ServiceProvider.GetRequiredService<ProductService>();

    var products = await productService.GetProductsAsync(1);

    if (!products.Any())
    {
        await seeder.SeedAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
