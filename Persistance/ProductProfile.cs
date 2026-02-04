using ASPNETCoreWebAPI_Pagination.Controllers;
using ASPNETCoreWebAPI_Pagination.Dtos.Products;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using AutoMapper;

namespace ASPNETCoreWebAPI_PaginationFilteringSearch.Persistence;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        // TODO: Mappa mot egenskaper som inte har samma namn
        CreateMap<Product, ProductDto>();
        CreateMap<Product, ProductUpdateDto>();
    }
}
