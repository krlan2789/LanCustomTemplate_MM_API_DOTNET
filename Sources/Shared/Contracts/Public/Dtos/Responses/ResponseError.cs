namespace Shared.Contracts.Public.Dtos.Responses;

public record class ResponseError(string Message) : BaseResponse(Message);

public record class ResponseError<T>(string Message, T Errors) : BaseResponse(Message);
