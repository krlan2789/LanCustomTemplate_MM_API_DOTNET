namespace Shared.Contracts.Public.Dtos.Responses;

public record class ResponseData<T>(string Message, T Data) : BaseResponse(Message);
