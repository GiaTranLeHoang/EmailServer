namespace EmailSenderApp.Models;

/// <summary>
/// Represents all user-supplied inputs required to compose and send an email via Gmail SMTP.
/// </summary>
public sealed class EmailMessageModel
{
    public string SmtpHost { get; set; } = "smtp.gmail.com";
    public int SmtpPort { get; set; } = 587;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string AppPassword { get; set; } = string.Empty;
    public string ToRecipients { get; set; } = string.Empty;
    public string CcRecipients { get; set; } = string.Empty;
    public string BccRecipients { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; }
    public List<string> AttachmentPaths { get; set; } = [];
}
