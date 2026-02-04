using ASPNETCoreWebAPI_Pagination.Dtos.Products;
using ASPNETCoreWebAPI_Pagination.Services;
using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace ASPNETCoreWebAPI_Pagination.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly ProductService _productService;
    private readonly IMapper _mapper;

    public ProductsController(
      ProductService productService,
      IMapper mapper)
    {
        _productService = productService;
        _mapper = mapper;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product is null) return NotFound(); // 404 Not Found

        // Projection
        // Mappa Product -> ProductDto
        var response = _mapper.Map<ProductDto>(product);

        return Ok(response);
    }


    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page, [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        // Hämta alla producter från databasen
        var products = await _productService.GetProductsAsync(page, pageSize);

        var totalCount = products.Count();

        //var result = new PagedResult<Product>(
        //    Items: products,
        //    TotalCount: totalCount,
        //    Page: page,
        //    PageSize: pageSize
        //);

        // Projection
        // Mappa IEnumerable<Product> -> IReadOnlyList<ProductDto>

        //IReadOnlyList<Product> productList = new List<Product>();

        var productDtos = _mapper.Map<IReadOnlyList<ProductDto>>(products);

        // DTO
        var response = new PagedResponse<ProductDto>(
            Data: productDtos,
            Metadata: new PageMetadata(page, pageSize, productDtos.Count, 0));

        return Ok(response);
    }

    // DTO Patch

    //[HttpPatch("{id:int}")]
    //public async Task<ActionResult<ProductDto>> Patch(
    //  int id,
    //  ProductUpdateDto dto)
    //{
    //    // TODO: Säkerställ att product inte är något som trackas av DbContext
    //    var product = await _productService.GetProductByIdAsync(id);

    //    if (product is null) return NotFound(); // 404 Not Found

    //    if (dto.Name != null)
    //        product.Name = dto.Name;

    //    if (dto.Description != null)
    //        product.Description = dto.Description;

    //    if (dto.Price.HasValue)
    //        product.Price = dto.Price.Value;

    //    if (dto.Category != null)
    //        product.Category = dto.Category;

    //    if (dto.InStock.HasValue)
    //        product.InStock = dto.InStock.Value;

    //    await _productService.UpdateProduct(product);

    //    var response = _mapper.Map<ProductDto>(product);

    //    return Ok(response); // 200 OK
    //}

    //[HttpPatch("{id:int}")]
    //public async Task<ActionResult> Patch(
    // int id,
    // ProductUpdateDto dto)
    //{
    //    // TODO: Säkerställ att product inte är något som trackas av DbContext
    //    var product = await _productService.GetProductByIdAsync(id);

    //    if (product is null) return NotFound(); // 404 Not Found

    //    if (dto.Name != null)
    //        product.Name = dto.Name;

    //    if (dto.Description != null)
    //        product.Description = dto.Description;

    //    if (dto.Price.HasValue)
    //        product.Price = dto.Price.Value;

    //    if (dto.Category != null)
    //        product.Category = dto.Category;

    //    if (dto.InStock.HasValue)
    //        product.InStock = dto.InStock.Value;

    //    await _productService.UpdateProduct(product);

    //    return NoContent(); // 204 No Content
    //}

    // JSON Patch

    // PATCH
    [HttpPatch("{id:int}")]
    public async Task<ActionResult> Patch(
        int id,
        [FromBody] JsonPatchDocument<ProductUpdateDto> patchDoc)
    {
        if (patchDoc is null) return BadRequest(); // 400 Bad Request

        var product = await _productService.GetProductByIdAsync(id);

        if (product is null) return NotFound(); // 404 Not Found

        // Mappa entitet till DTO (endast de fält som får patchas)
        var updateDto = _mapper.Map<ProductUpdateDto>(product);

        // Applicera operationer på update-DTO - fånga upp fel i ModelState
        patchDoc.ApplyTo(updateDto, ModelState);

        // Validera DTO
        TryValidateModel(updateDto);

        // Vid valideringsfel, returnera standard felsvar
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState); // 400 Bad Request + ProblemDetails-body

        product.Name = updateDto.Name!;
        product.Description = updateDto.Description!;
        product.Price = updateDto.Price.Value;
        product.Category = updateDto.Category!;
        product.InStock = updateDto.InStock.Value;

        await _productService.UpdateProduct(product);

        return NoContent(); // 204 No Content
    }

    //// DELETE /api/products/1
    //[HttpDelete("{id}")]
    //public async Task<IActionResult> Delete(int id)
    //{
    //    // Hard delete
    //    var deleted = await _productService.DeleteProduct(id);

    //    if (!deleted) return NotFound(); // 404 Not Found

    //    return NoContent(); // 204 No Content
    //}


    //// DELETE /api/products/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Hard delete
        var deleted = await _productService.DeleteProduct(id);

        if (!deleted) return NotFound(); // 404 Not Found

        return NoContent(); // 204 No Content
    }
}

// INTE EN DTO - representerar svaret på en fråga i systemet.
public sealed record PagedResult<T>(
  IReadOnlyList<T> Items,
  int TotalCount,
  int Page,
  int PageSize
);

// DTO - PagedResponse är hur svaret ser ut på internet / del av API-kontraktet
public sealed record PagedResponse<T>(
  IReadOnlyList<T> Data,
  PageMetadata Metadata
);

public sealed record PageMetadata(
  int Page,
  int PageSize,
  int TotalCount,
  int TotalPages
);



