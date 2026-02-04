namespace ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }
    public bool InStock { get; set; }
    public string InternalCode { get; set; }
    public bool IsDeleted { get; private set; }

    public void Deleted() => IsDeleted = true;

    public void Restore() => IsDeleted = false;
}
