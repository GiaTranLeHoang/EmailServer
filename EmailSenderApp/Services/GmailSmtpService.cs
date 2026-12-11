using System.Net.Sockets;
using System.Text;
using EmailSenderApp.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EmailSenderApp.Services;

/// <summary>
/// Builds UTF-8 MIME emails with attachments and sends them via Gmail SMTP (STARTTLS / SSL).
/// </summary>
public sealed class GmailSmtpService
{
    public const long MaxTotalAttachmentBytes = 25L * 1024 * 1024;
    private const int MaxDataLinesInLog = 25;

    public static string NormalizeAppPassword(string? rawPassword)
    {
        if (string.IsNullOrEmpty(rawPassword))
        {
            return string.Empty;
        }

        return string.Concat(rawPassword.Where(c => !char.IsWhiteSpace(c)));
    }

    public static List<MailboxAddress> ParseRecipients(string? raw, bool required, string fieldLabel)
    {
        var results = new List<MailboxAddress>();
        if (!string.IsNullOrWhiteSpace(raw))
        {
            var tokens = raw.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var token in tokens)
            {
                results.Add(ParseSingleEmailAddress(token, fieldLabel));
            }
        }

        if (required && results.Count == 0)
        {
            throw new ArgumentException($"Vui lòng nhập ít nhất một địa chỉ email hợp lệ cho mục {fieldLabel}.");
        }

        return results;
    }

    public Task<EmailSendResult> SendEmailAsync(EmailMessageModel model, CancellationToken cancellationToken = default)
        => SendEmailAsync(model, secureOptionsOverride: null, cancellationToken);

    internal async Task<EmailSendResult> SendEmailAsync(
        EmailMessageModel model,
        SecureSocketOptions? secureOptionsOverride,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(model);

        if (string.IsNullOrWhiteSpace(model.SmtpHost))
        {
            throw new ArgumentException("Vui lòng nhập địa chỉ máy chủ SMTP (ví dụ: smtp.gmail.com).");
        }

        if (model.SmtpPort is < 1 or > 65535)
        {
            throw new ArgumentException("Cổng SMTP phải nằm trong khoảng từ 1 đến 65535.");
        }

        var senderAddress = ParseSingleEmailAddress(model.SenderEmail, "Email người gửi");
        var normalizedPassword = NormalizeAppPassword(model.AppPassword);
        if (string.IsNullOrEmpty(normalizedPassword))
        {
            throw new ArgumentException("Vui lòng nhập App Password (16 ký tự) của tài khoản Gmail.");
        }

        var toList = ParseRecipients(model.ToRecipients, required: true, "Người nhận (To)");
        var ccList = ParseRecipients(model.CcRecipients, required: false, "CC");
        var bccList = ParseRecipients(model.BccRecipients, required: false, "BCC");

        if (string.IsNullOrWhiteSpace(model.Subject))
        {
            throw new ArgumentException("Vui lòng nhập tiêu đề email.");
        }

        ValidateAttachments(model.AttachmentPaths);

        using var message = await BuildMimeMessageAsync(model, senderAddress, toList, ccList, bccList, cancellationToken);

        using var logStream = new MemoryStream();
        string serverResponse;

        try
        {
            using (var logger = new ProtocolLogger(logStream, leaveOpen: true))
            using (var client = new SmtpClient(logger))
            {
                var secureOption = secureOptionsOverride ?? (model.SmtpPort == 465
                    ? SecureSocketOptions.SslOnConnect
                    : SecureSocketOptions.StartTls);

                await client.ConnectAsync(model.SmtpHost.Trim(), model.SmtpPort, secureOption, cancellationToken);
                await client.AuthenticateAsync(senderAddress.Address, normalizedPassword, cancellationToken);
                var sendResult = await client.SendAsync(message, cancellationToken);
                serverResponse = sendResult.ResponseText;
                await client.DisconnectAsync(true, cancellationToken);
            }
        }
        catch (AuthenticationException ex)
        {
            throw new InvalidOperationException(
                "Xác thực Gmail thất bại. Vui lòng kiểm tra lại địa chỉ Gmail và App Password 16 ký tự (tạo tại myaccount.google.com/apppasswords).",
                ex);
        }
        catch (SmtpCommandException ex)
        {
            throw new InvalidOperationException($"Lỗi lệnh SMTP ({ex.StatusCode}): {ex.Message}", ex);
        }
        catch (SmtpProtocolException ex)
        {
            throw new InvalidOperationException($"Lỗi giao thức SMTP: {ex.Message}", ex);
        }
        catch (SocketException ex)
        {
            throw new InvalidOperationException(
                $"Không thể kết nối tới máy chủ SMTP ({model.SmtpHost.Trim()}:{model.SmtpPort}). Vui lòng kiểm tra kết nối mạng.",
                ex);
        }

        var rawLog = Encoding.UTF8.GetString(logStream.ToArray());
        var redactedLog = RedactProtocolLog(rawLog);
        return new EmailSendResult(serverResponse, redactedLog);
    }

    private static MailboxAddress ParseSingleEmailAddress(string? rawAddress, string fieldLabel)
    {
        var trimmed = rawAddress?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(trimmed) || !MailboxAddress.TryParse(trimmed, out var parsed))
        {
            throw new ArgumentException($"Địa chỉ email không hợp lệ ở mục {fieldLabel}: \"{trimmed}\".");
        }

        var atIndex = parsed.Address.IndexOf('@');
        if (atIndex <= 0 || atIndex >= parsed.Address.Length - 1)
        {
            throw new ArgumentException($"Địa chỉ email không hợp lệ ở mục {fieldLabel}: \"{trimmed}\".");
        }

        var domain = parsed.Address[(atIndex + 1)..];
        if (!domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.'))
        {
            throw new ArgumentException($"Tên miền email không hợp lệ ở mục {fieldLabel}: \"{trimmed}\".");
        }

        return parsed;
    }

    internal static void ValidateAttachments(IReadOnlyCollection<string> attachmentPaths)
    {
        long totalBytes = 0;
        foreach (var path in attachmentPaths)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                throw new ArgumentException($"Không tìm thấy tệp đính kèm: \"{path}\".");
            }

            totalBytes += new FileInfo(path).Length;
        }

        if (totalBytes > MaxTotalAttachmentBytes)
        {
            throw new ArgumentException(
                $"Tổng dung lượng tệp đính kèm vượt quá giới hạn 25 MB của Gmail ({FormatFileSize(totalBytes)}).");
        }
    }

    internal static async Task<MimeMessage> BuildMimeMessageAsync(
        EmailMessageModel model,
        MailboxAddress senderAddress,
        IEnumerable<MailboxAddress> toList,
        IEnumerable<MailboxAddress> ccList,
        IEnumerable<MailboxAddress> bccList,
        CancellationToken cancellationToken)
    {
        var message = new MimeMessage();

        var displayName = string.IsNullOrWhiteSpace(model.SenderName)
            ? senderAddress.Address
            : model.SenderName.Trim();

        message.From.Add(new MailboxAddress(Encoding.UTF8, displayName, senderAddress.Address));
        message.To.AddRange(toList);
        message.Cc.AddRange(ccList);
        message.Bcc.AddRange(bccList);
        message.Subject = model.Subject.Trim();

        var builder = new BodyBuilder();
        if (model.IsHtml)
        {
            builder.HtmlBody = model.Body;
        }
        else
        {
            builder.TextBody = model.Body;
        }

        foreach (var filePath in model.AttachmentPaths)
        {
            var entity = await builder.Attachments.AddAsync(filePath, cancellationToken);
            EnsureUtf8AttachmentFileName(entity);
        }

        message.Body = builder.ToMessageBody();
        return message;
    }

    private static void EnsureUtf8AttachmentFileName(MimeEntity entity)
    {
        if (entity.ContentDisposition is not null)
        {
            var filenameParam = entity.ContentDisposition.Parameters
                .FirstOrDefault(p => p.Name.Equals("filename", StringComparison.OrdinalIgnoreCase));
            if (filenameParam is not null)
            {
                filenameParam.Encoding = Encoding.UTF8;
            }
        }

        if (entity.ContentType is not null)
        {
            var nameParam = entity.ContentType.Parameters
                .FirstOrDefault(p => p.Name.Equals("name", StringComparison.OrdinalIgnoreCase));
            if (nameParam is not null)
            {
                nameParam.Encoding = Encoding.UTF8;
            }
        }
    }

    internal static string RedactProtocolLog(string rawLog)
    {
        if (string.IsNullOrEmpty(rawLog))
        {
            return string.Empty;
        }

        var lines = rawLog.Replace("\r\n", "\n").Split('\n');
        var sb = new StringBuilder();
        var expectCredentialResponse = false;
        var inDataPayload = false;
        var dataLinesShown = 0;
        var omittedDataPayload = false;

        foreach (var rawLine in lines)
        {
            var line = rawLine.TrimEnd('\r');

            if (inDataPayload)
            {
                if (line == "C: .")
                {
                    if (omittedDataPayload)
                    {
                        sb.AppendLine("... [Đã rút gọn phần nội dung MIME / tệp đính kèm Base64] ...");
                    }

                    sb.AppendLine(line);
                    inDataPayload = false;
                    omittedDataPayload = false;
                    continue;
                }

                if (dataLinesShown < MaxDataLinesInLog)
                {
                    sb.AppendLine(line);
                    dataLinesShown++;
                }
                else
                {
                    omittedDataPayload = true;
                }

                continue;
            }

            if (expectCredentialResponse && line.StartsWith("C: ", StringComparison.Ordinal))
            {
                sb.AppendLine("C: [REDACTED BASE64 CREDENTIAL]");
                expectCredentialResponse = false;
                continue;
            }

            if (line.StartsWith("C: AUTH ", StringComparison.OrdinalIgnoreCase))
            {
                sb.AppendLine("C: AUTH [REDACTED]");
                expectCredentialResponse = false;
                continue;
            }

            if (line.StartsWith("S: 334 ", StringComparison.Ordinal))
            {
                sb.AppendLine(line);
                expectCredentialResponse = true;
                continue;
            }

            if (line.StartsWith("S: 354 ", StringComparison.Ordinal))
            {
                sb.AppendLine(line);
                inDataPayload = true;
                dataLinesShown = 0;
                omittedDataPayload = false;
                continue;
            }

            expectCredentialResponse = false;
            sb.AppendLine(line);
        }

        return sb.ToString().TrimEnd();
    }

    public static string FormatFileSize(long bytes)
    {
        const double kb = 1024.0;
        const double mb = kb * 1024.0;

        if (bytes >= mb)
        {
            return $"{bytes / mb:0.##} MB";
        }

        if (bytes >= kb)
        {
            return $"{bytes / kb:0.##} KB";
        }

        return $"{bytes} B";
    }
}
