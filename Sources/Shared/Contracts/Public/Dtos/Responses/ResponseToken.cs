namespace Shared.Contracts.Public.Dtos.Responses;

public record class ResponseToken(string Message, string Token) : BaseResponse(Message);
