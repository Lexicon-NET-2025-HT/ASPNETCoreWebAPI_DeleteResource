using ASPNETCoreWebAPI_PaginationFilteringSearch.Entities;
using Microsoft.EntityFrameworkCore;

namespace ASPNETCoreWebAPI_PaginationFilteringSearch.Persistance;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
      : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
}
