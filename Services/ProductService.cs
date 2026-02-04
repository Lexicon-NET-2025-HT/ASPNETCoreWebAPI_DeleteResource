using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;

namespace ASPNETCoreWebAPI_Pagination.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
      IProductRepository productRepository,
      IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }
        
    public async Task<IEnumerable<Product>> GetProductsAsync(int page, int pageSize = 10)
        => await _productRepository.GetAllAsync(page, pageSize);

    public async Task<Product?> GetProductByIdAsync(int id)
      => await _productRepository.GetByIdAsync(id);

    public async Task CreateAsync(Product product)
    {
        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveAsync();
    }

    public async Task CreateAsync(IEnumerable<Product> products)
    {
        await _productRepository.AddRangeAsync(products);
        await _unitOfWork.SaveAsync();
    }

    public async Task UpdateProduct(Product product)
    {
        await _productRepository.Update(product);
        await _unitOfWork.SaveAsync();
    }

    public async Task<bool> DeleteProduct(int id)
    {
        var rows = await _productRepository.DeleteAsync(id);
        return rows > 0;
    }
}

