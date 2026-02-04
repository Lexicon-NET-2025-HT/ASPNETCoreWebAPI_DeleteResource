using System.ComponentModel.DataAnnotations;

namespace ASPNETCoreWebAPI_Pagination.Controllers;

public record ProductUpdateDto(
  [MaxLength(25)]
  string? Name,

  [MaxLength(250)]
  string? Description,

  [MaxLength(25)]
  string? Category,

  [Range(0, 1_000_000)]
  decimal? Price,

  bool? InStock
);
