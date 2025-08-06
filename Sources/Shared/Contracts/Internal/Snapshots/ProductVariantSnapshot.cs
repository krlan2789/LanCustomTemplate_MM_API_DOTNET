namespace Shared.Contracts.Internal.Snapshots;

public record class ProductVariantSnapshot
(
    string Id,
    string ProductId,
    string Name,
    string Size,
    string Color,
    string ColorCode,
    ulong Price,
    string[] Images
);
