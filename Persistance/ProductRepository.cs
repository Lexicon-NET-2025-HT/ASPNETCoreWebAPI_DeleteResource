using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCoreWebAPI_Pagination.Persistance;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _applicationDbContext;

    public ProductRepository(ApplicationDbContext applicationDbContext)
    {
        _applicationDbContext = applicationDbContext;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize)
   =>   await _applicationDbContext.Products
            .Where(x => !x.IsDeleted)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    /*
SELECT [p].[Id], [p].[Name], [p].[Price], ...
FROM [Products] AS [p]
ORDER BY [p].[Id]
OFFSET @__p_0 ROWS FETCH NEXT @__p_1 ROWS ONLY;
     */

    public async Task<Product?> GetByIdAsync(int id)
        // TODO Returnera som untracked?
        => await _applicationDbContext
        .Products
        .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

    public async Task AddAsync(Product product)
    {
        await _applicationDbContext.Products.AddAsync(product);
    }

    public async Task AddRangeAsync(IEnumerable<Product> products)
      => await _applicationDbContext.Products.AddRangeAsync(products);

    public async Task Update(Product product)
    {
        // TODO Behöver kontroller att produkten finns och är markerad som raderad,
        // i så fall kasta InvalidOperationException

        // Vi utgår ifrån att produkten inte är "trackad" - vi 
        // uppdaterar samtliga kolumner, även de som inte förändrats
        _applicationDbContext.Products.Update(product);

        var rows = await _applicationDbContext.SaveChangesAsync();

        // Om inga rader påverkades fanns inte entiteten, meddela användaren detta
        if (rows == 0)
            throw new InvalidOperationException($"Product with id {product.Id} not found.");
    }
    
    public async Task<int> DeleteAsync(int id)
    {
        var product = await _applicationDbContext.Products.FindAsync(id);

        if (product is null || product.IsDeleted) return 0;

        product.Deleted();
        
        await _applicationDbContext.SaveChangesAsync();

        return 1;
    }
}
