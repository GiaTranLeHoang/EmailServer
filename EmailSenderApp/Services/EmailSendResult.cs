namespace EmailSenderApp.Services;

/// <summary>
/// Represents the outcome of a successful SMTP send operation, including the sanitized protocol log.
/// </summary>
public sealed record EmailSendResult(string ServerResponse, string RedactedProtocolLog);
