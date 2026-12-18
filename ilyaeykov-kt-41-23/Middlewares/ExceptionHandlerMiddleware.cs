using System.Net;

namespace ilyaeykov_kt_41_23.Middlewares;

public class ExceptionHandlerMiddleware
{
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;
    private readonly RequestDelegate _next;

    public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Exception");

            var httpResponse = context.Response;
            if (httpResponse.HasStarted)
            {
                throw;
            }

            httpResponse.ContentType = "application/json";
            var responseModel = new ResponseModel<object>
            {
                Succeeded = false,
                Message = exception.Message
            };

            switch (exception)
            {
                default:
                    httpResponse.StatusCode = (int)HttpStatusCode.InternalServerError;
                    if (exception.InnerException is { } innerException)
                    {
                        responseModel.Errors.Add(innerException.Message);
                    }

                    break;
            }

            await httpResponse.WriteAsJsonAsync(responseModel);
        }
    }
}

public class ResponseModel<T>
{
    public bool Succeeded { get; set; }
    public string? Message { get; set; }
    public List<string> Errors { get; set; } = new();
    public T? Data { get; set; }

    public ResponseModel()
    {
    }

    public ResponseModel(T data, string? message = null)
    {
        Succeeded = true;
        Message = message;
        Data = data;
    }

    public ResponseModel(string message)
    {
        Succeeded = true;
        Message = message;
    }
}
