using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using Bogus;

namespace ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;

public static class ProductFaker
{
    public static Faker<Product> GetFaker()
    {
        return new Faker<Product>("sv")
          .RuleFor(p => p.Name, f => f.Commerce.ProductName())
          .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
          .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price(50, 500)))
          .RuleFor(p => p.Category, f => f.Commerce.Categories(1)[0])
          .RuleFor(p => p.InStock, f => f.Random.Bool())
          .RuleFor(p => p.InternalCode, f => f.Random.AlphaNumeric(8).ToUpper());
    }
}
