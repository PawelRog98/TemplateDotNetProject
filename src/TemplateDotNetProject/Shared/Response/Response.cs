namespace TemplateDotNetProject.Shared.Response;

public class Response<T>
{
    public T? Data { get; set; }
    public bool Success { get; set; } = true;
    public string[]? Errors { get; set; }
    public object? MetaData { get; set; }
    public string Message { get; set; } = string.Empty;

    public Response()
    {
    }

    public Response(T? data)
    {
        Data = data;
    }
}
