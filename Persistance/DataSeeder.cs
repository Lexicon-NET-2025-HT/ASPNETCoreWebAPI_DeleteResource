using ASPNETCoreWebAPI_Pagination.Services;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;

namespace ASPNETCoreWebAPI_Pagination.Persistance;

public class DataSeeder
{
    private readonly ProductService _productService;

    public DataSeeder(ProductService productService)
    {
        _productService = productService;
    }

    public async Task SeedAsync()
    {
        await SeedProductsAsync(1000);
    }

    private async Task SeedProductsAsync(int count)
    {
        var faker = ProductFaker.GetFaker();

        var products = faker.Generate(count);

        await _productService.CreateAsync(products);

    }
}
