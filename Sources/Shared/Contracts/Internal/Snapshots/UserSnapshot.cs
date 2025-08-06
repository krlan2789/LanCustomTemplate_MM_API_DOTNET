namespace Shared.Contracts.Internal.Snapshots;

internal record class UserSnapshot
(
    string Id,
    string Email,
    string Username,
    string PasswordHash
);