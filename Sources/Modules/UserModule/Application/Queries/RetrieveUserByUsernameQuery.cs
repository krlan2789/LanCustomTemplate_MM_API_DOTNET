using System.ComponentModel.DataAnnotations;

namespace UserModule.Application.Queries;

public record class RetrieveUserByUsernameQuery
(
    [Required, StringLength(128)] string Username
);
