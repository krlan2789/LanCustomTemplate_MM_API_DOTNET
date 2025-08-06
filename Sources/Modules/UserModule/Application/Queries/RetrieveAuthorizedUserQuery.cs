using System.ComponentModel.DataAnnotations;

namespace UserModule.Application.Queries;

public record class RetrieveAuthorizedUserQuery
(
    [Required, StringLength(128)] string Username
);
