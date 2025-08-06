using Shared.Contracts.Internal.Snapshots;

namespace Shared.Contracts.Internal.Interfaces;

public interface IProductProvider
{
    internal Task<List<ProductVariantSnapshot>?> GetProductVariantsByIdsAsync(string[] ids);
    internal Task<ProductVariantSnapshot?> GetProductVariantBySlugAsync(string slug);
    internal Task<List<ProductVariantSnapshot>?> GetProductVariantsByProductSlugAsync(string productSlug);
}
