namespace Shared.Contracts.Public.Dtos;

public record class PaginatedResults<T>
(
    int ItemSize,
    ulong TotalItems,
    ushort PageNumber,
    ushort TotalPages,
    T Items
);
