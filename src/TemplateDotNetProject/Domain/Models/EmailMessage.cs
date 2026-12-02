namespace TemplateDotNetProject.Domain.Models;

public class EmailMessage
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? Body { get; set; }
    public string HtmlBody { get; set; } = string.Empty;
}
