using System.ComponentModel.DataAnnotations;

namespace CredentialModule.Application.Queries;

public record class FetchUserByUsernameQuery
(
    [Required] string Username
);
