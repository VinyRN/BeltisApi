namespace Auction.Core.Dto.Response;

public class ReturnResponseDto
{
    public bool Error { get; set; }
    public int StatusCode { get; set; }
    public object? Data { get; set; }
    public List<string>? Errors { get; set; }

    public static ReturnResponseDto Success(object? data, int statusCode = 200) => new()
    {
        Error = false,
        StatusCode = statusCode,
        Data = data,
        Errors = null
    };

    public static ReturnResponseDto Failure(params string[] errors) => new()
    {
        Error = true,
        StatusCode = 400,
        Data = null,
        Errors = errors.ToList()
    };

    public static ReturnResponseDto NotFound(params string[] errors) => new()
    {
        Error = true,
        StatusCode = 404,
        Data = null,
        Errors = errors.ToList()
    };
}
