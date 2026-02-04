using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;

namespace ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;

public interface IProductRepository
{
    Task AddAsync(Product product);
    Task AddRangeAsync(IEnumerable<Product> product);
    Task<int> DeleteAsync(int id);
    Task<IEnumerable<Product>> GetAllAsync(int page, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    Task Update(Product product);
}
