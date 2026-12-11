using System.Net;
using System.Net.Sockets;
using System.Text;
using EmailSenderApp.Models;
using EmailSenderApp.Services;
using MailKit.Security;
using MimeKit;
using Xunit;

namespace EmailSenderApp.Tests;

public sealed class GmailSmtpServiceTests
{
    [Theory]
    [InlineData("abcd efgh ijkl mnop", "abcdefghijklmnop")]
    [InlineData(" abcd\tefgh\r\nijkl  mnop ", "abcdefghijklmnop")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void NormalizeAppPassword_RemovesSpacesTabsAndNewlines(string? input, string expected)
    {
        var actual = GmailSmtpService.NormalizeAppPassword(input);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ParseRecipients_SupportsCommaAndSemicolon_AndTrimsWhitespace()
    {
        var list = GmailSmtpService.ParseRecipients(
            " user1@gmail.com , user2@uit.edu.vn; user3@outlook.com ",
            required: true,
            "To");

        Assert.Equal(3, list.Count);
        Assert.Equal("user1@gmail.com", list[0].Address);
        Assert.Equal("user2@uit.edu.vn", list[1].Address);
        Assert.Equal("user3@outlook.com", list[2].Address);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("   ", true)]
    [InlineData("not-an-email", false)]
    [InlineData("user@localhost", false)]
    [InlineData("user@.com", false)]
    public void ParseRecipients_ThrowsWhenRequiredAndEmpty_OrInvalidEmail(string input, bool required)
    {
        Assert.Throws<ArgumentException>(() => GmailSmtpService.ParseRecipients(input, required, "Người nhận"));
    }

    [Fact]
    public async Task BuildMimeMessageAsync_PreservesVietnameseUtf8_AcrossHeadersBodyAndAttachmentFilename()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), $"EmailSenderTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var attachmentPath = Path.Combine(tempDir, "Tài liệu kiểm thử tiếng Việt.txt");

        try
        {
            await File.WriteAllTextAsync(attachmentPath, "Nội dung tệp đính kèm có dấu tiếng Việt: ă, â, đ, ê, ô, ơ, ư.", Encoding.UTF8);

            var model = new EmailMessageModel
            {
                SenderEmail = "nguoigui@gmail.com",
                SenderName = "Nguyễn Văn Ánh",
                Subject = "Kiểm tra gửi email tiếng Việt – NT106",
                Body = "Xin chào thầy/cô và các bạn,\r\nĐây là nội dung tiếng Việt có dấu đầy đủ: ă, â, đ, ê, ô, ơ, ư.",
                IsHtml = false,
                AttachmentPaths = [attachmentPath]
            };

            var sender = new MailboxAddress("Nguyễn Văn Ánh", "nguoigui@gmail.com");
            var toList = GmailSmtpService.ParseRecipients("nguoinhan@gmail.com", required: true, "To");
            var ccList = GmailSmtpService.ParseRecipients("donggui@uit.edu.vn", required: false, "CC");
            var bccList = GmailSmtpService.ParseRecipients("ancanh@outlook.com", required: false, "BCC");

            using var message = await GmailSmtpService.BuildMimeMessageAsync(
                model,
                sender,
                toList,
                ccList,
                bccList,
                CancellationToken.None);

            using var memory = new MemoryStream();
            await message.WriteToAsync(memory);
            memory.Position = 0;

            using var loaded = await MimeMessage.LoadAsync(memory);

            var fromMailbox = Assert.Single(loaded.From.Mailboxes);
            Assert.Equal("Nguyễn Văn Ánh", fromMailbox.Name);
            Assert.Equal("nguoigui@gmail.com", fromMailbox.Address);
            Assert.Equal("nguoinhan@gmail.com", Assert.Single(loaded.To.Mailboxes).Address);
            Assert.Equal("donggui@uit.edu.vn", Assert.Single(loaded.Cc.Mailboxes).Address);
            Assert.Equal("ancanh@outlook.com", Assert.Single(loaded.Bcc.Mailboxes).Address);
            Assert.Equal("Kiểm tra gửi email tiếng Việt – NT106", loaded.Subject);
            Assert.Contains("Đây là nội dung tiếng Việt có dấu đầy đủ: ă, â, đ, ê, ô, ơ, ư.", loaded.TextBody);

            var attachment = Assert.Single(loaded.Attachments);
            Assert.Equal("Tài liệu kiểm thử tiếng Việt.txt", attachment.ContentDisposition?.FileName);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task BuildMimeMessageAsync_HtmlMode_SetsVietnameseHtmlBody()
    {
        var model = new EmailMessageModel
        {
            SenderEmail = "sender@gmail.com",
            Subject = "Thử nghiệm HTML tiếng Việt",
            Body = "<h3>Xin chào!</h3><p>Nội dung <b>HTML</b> tiếng Việt có dấu.</p>",
            IsHtml = true
        };

        var sender = new MailboxAddress("Sender", "sender@gmail.com");
        var toList = GmailSmtpService.ParseRecipients("receiver@gmail.com", required: true, "To");

        using var message = await GmailSmtpService.BuildMimeMessageAsync(
            model,
            sender,
            toList,
            [],
            [],
            CancellationToken.None);

        Assert.Null(message.TextBody);
        Assert.Contains("<h3>Xin chào!</h3>", message.HtmlBody);
        Assert.Contains("tiếng Việt có dấu", message.HtmlBody);
    }

    [Fact]
    public void ValidateAttachments_ThrowsForMissingFile()
    {
        var missingPath = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}.pdf");
        Assert.Throws<ArgumentException>(() => GmailSmtpService.ValidateAttachments([missingPath]));
    }

    [Fact]
    public void ValidateAttachments_ThrowsWhenTotalSizeExceeds25MB()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"oversized-{Guid.NewGuid():N}.bin");
        try
        {
            using (var fs = new FileStream(tempFile, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                fs.SetLength(GmailSmtpService.MaxTotalAttachmentBytes + 1);
            }

            var ex = Assert.Throws<ArgumentException>(() => GmailSmtpService.ValidateAttachments([tempFile]));
            Assert.Contains("25 MB", ex.Message);
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public void RedactProtocolLog_MasksAuthCredentials_AndPreservesSmtpCommandsAnd250()
    {
        var rawLines = new List<string>
        {
            "S: 220 smtp.gmail.com ESMTP ready",
            "C: EHLO localhost",
            "S: 250-STARTTLS",
            "C: STARTTLS",
            "S: 220 2.0.0 Ready to start TLS",
            "C: EHLO localhost",
            "S: 250-AUTH LOGIN PLAIN",
            "C: AUTH PLAIN SECRET_INLINE_TOKEN_123",
            "C: AUTH LOGIN",
            "S: 334 VXNlcm5hbWU6",
            "C: dGVzdEBnbWFpbC5jb20=",
            "S: 334 UGFzc3dvcmQ6",
            "C: FAKE_SECRET_PASSWORD_BASE64",
            "S: 235 2.7.0 Accepted",
            "C: MAIL FROM:<test@gmail.com>",
            "S: 250 2.1.0 OK",
            "C: RCPT TO:<dest@uit.edu.vn>",
            "S: 250 2.1.5 OK",
            "C: DATA",
            "S: 354 Go ahead"
        };

        for (var i = 0; i < 40; i++)
        {
            rawLines.Add($"C: Base64Line_{i:D2}_AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA");
        }

        rawLines.Add("C: .");
        rawLines.Add("S: 250 2.0.0 OK 123456 - gsmtp");
        rawLines.Add("C: QUIT");
        rawLines.Add("S: 221 2.0.0 closing connection");

        var redacted = GmailSmtpService.RedactProtocolLog(string.Join("\r\n", rawLines));

        Assert.DoesNotContain("SECRET_INLINE_TOKEN_123", redacted);
        Assert.DoesNotContain("dGVzdEBnbWFpbC5jb20=", redacted);
        Assert.DoesNotContain("FAKE_SECRET_PASSWORD_BASE64", redacted);
        Assert.DoesNotContain("Base64Line_35", redacted);

        Assert.Contains("C: EHLO localhost", redacted);
        Assert.Contains("C: STARTTLS", redacted);
        Assert.Contains("C: AUTH [REDACTED]", redacted);
        Assert.Contains("C: [REDACTED BASE64 CREDENTIAL]", redacted);
        Assert.Contains("C: MAIL FROM:<test@gmail.com>", redacted);
        Assert.Contains("C: RCPT TO:<dest@uit.edu.vn>", redacted);
        Assert.Contains("C: DATA", redacted);
        Assert.Contains("Đã rút gọn phần nội dung MIME", redacted);
        Assert.Contains("C: .", redacted);
        Assert.Contains("S: 250 2.0.0 OK 123456 - gsmtp", redacted);
    }

    [Theory]
    [InlineData(512, "512 B")]
    [InlineData(2048, "2 KB")]
    [InlineData(1024L * 1024L * 3, "3 MB")]
    public void FormatFileSize_FormatsBytesKilobytesAndMegabytes(long bytes, string expected)
    {
        Assert.Equal(expected, GmailSmtpService.FormatFileSize(bytes));
    }

    [Theory]
    [InlineData("", 587, "user@gmail.com", "secret", "to@gmail.com", "Subject")]
    [InlineData("smtp.gmail.com", 0, "user@gmail.com", "secret", "to@gmail.com", "Subject")]
    [InlineData("smtp.gmail.com", 587, "bad-email", "secret", "to@gmail.com", "Subject")]
    [InlineData("smtp.gmail.com", 587, "user@gmail.com", "   ", "to@gmail.com", "Subject")]
    [InlineData("smtp.gmail.com", 587, "user@gmail.com", "secret", "", "Subject")]
    [InlineData("smtp.gmail.com", 587, "user@gmail.com", "secret", "to@gmail.com", "   ")]
    public async Task SendEmailAsync_ValidatesRequiredFields(
        string host,
        int port,
        string sender,
        string appPassword,
        string to,
        string subject)
    {
        var service = new GmailSmtpService();
        var model = new EmailMessageModel
        {
            SmtpHost = host,
            SmtpPort = port,
            SenderEmail = sender,
            AppPassword = appPassword,
            ToRecipients = to,
            Subject = subject,
            Body = "Nội dung kiểm thử"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.SendEmailAsync(model, SecureSocketOptions.None));
    }

    [Fact]
    public async Task SendEmailAsync_EndToEndOverLoopbackSmtp_SendsVietnameseUtf8AttachmentAndRedactsLog()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var tempDir = Path.Combine(Path.GetTempPath(), $"EmailLoopback_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
        var attachmentPath = Path.Combine(tempDir, "Báo cáo mạng máy tính.txt");

        try
        {
            const string attachmentText = "Nội dung tệp đính kèm tiếng Việt: ă, â, đ, ê, ô, ơ, ư.";
            await File.WriteAllTextAsync(attachmentPath, attachmentText, new UTF8Encoding(false), cts.Token);

            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;

            var capture = new CapturedSmtpTransaction();
            var serverTask = RunLoopbackSmtpServerAsync(listener, capture, rejectAuth: false, cts.Token);

            var service = new GmailSmtpService();
            var model = new EmailMessageModel
            {
                SmtpHost = "127.0.0.1",
                SmtpPort = port,
                SenderEmail = "nguoigui@gmail.com",
                SenderName = "Nguyễn Văn Ánh",
                AppPassword = "fake pass word 1234",
                ToRecipients = "nguoinhan@gmail.com",
                CcRecipients = "donggui@uit.edu.vn",
                BccRecipients = "ancanh@outlook.com",
                Subject = "Kiểm tra gửi email tiếng Việt qua SMTP – NT106",
                Body = "Xin chào,\r\nĐây là thư kiểm thử end-to-end tiếng Việt có dấu.\r\n.Dòng bắt đầu bằng dấu chấm để kiểm tra dot-stuffing.",
                IsHtml = false,
                AttachmentPaths = [attachmentPath]
            };

            var result = await service.SendEmailAsync(model, SecureSocketOptions.None, cts.Token);
            await serverTask;

            Assert.Contains("2.0.0 OK test-queue-id - mock", result.ServerResponse);

            Assert.Equal(3, capture.EnvelopeRecipients.Count);
            Assert.Contains("nguoinhan@gmail.com", capture.EnvelopeRecipients);
            Assert.Contains("donggui@uit.edu.vn", capture.EnvelopeRecipients);
            Assert.Contains("ancanh@outlook.com", capture.EnvelopeRecipients);

            using var mimeStream = new MemoryStream(Encoding.UTF8.GetBytes(capture.RawMimeData));
            using var transmitted = await MimeMessage.LoadAsync(mimeStream, cts.Token);

            Assert.Equal("Nguyễn Văn Ánh", Assert.Single(transmitted.From.Mailboxes).Name);
            Assert.Equal("Kiểm tra gửi email tiếng Việt qua SMTP – NT106", transmitted.Subject);
            Assert.Contains("Đây là thư kiểm thử end-to-end tiếng Việt có dấu.", transmitted.TextBody);
            Assert.Contains(".Dòng bắt đầu bằng dấu chấm", transmitted.TextBody);
            Assert.Empty(transmitted.Bcc);

            var attachment = Assert.IsAssignableFrom<MimePart>(Assert.Single(transmitted.Attachments));
            Assert.Equal("Báo cáo mạng máy tính.txt", attachment.FileName);
            Assert.NotNull(attachment.Content);
            using var decodedAttachment = new MemoryStream();
            await attachment.Content.DecodeToAsync(decodedAttachment, cts.Token);
            Assert.Equal(attachmentText, Encoding.UTF8.GetString(decodedAttachment.ToArray()));

            Assert.DoesNotContain("fakepassword1234", result.RedactedProtocolLog);
            Assert.DoesNotContain(Convert.ToBase64String(Encoding.UTF8.GetBytes("fakepassword1234")), result.RedactedProtocolLog);
            Assert.Contains("C: EHLO", result.RedactedProtocolLog);
            Assert.Contains("C: AUTH [REDACTED]", result.RedactedProtocolLog);
            Assert.Contains("C: MAIL FROM:<nguoigui@gmail.com>", result.RedactedProtocolLog);
            Assert.Contains("C: RCPT TO:<ancanh@outlook.com>", result.RedactedProtocolLog);
            Assert.Contains("C: DATA", result.RedactedProtocolLog);
            Assert.Contains("250 2.0.0 OK test-queue-id - mock", result.RedactedProtocolLog);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }

    [Fact]
    public async Task SendEmailAsync_WhenServerRejectsAuth_ThrowsFriendlyVietnameseError()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((IPEndPoint)listener.LocalEndpoint).Port;

        var capture = new CapturedSmtpTransaction();
        var serverTask = RunLoopbackSmtpServerAsync(listener, capture, rejectAuth: true, cts.Token);

        var service = new GmailSmtpService();
        var model = new EmailMessageModel
        {
            SmtpHost = "127.0.0.1",
            SmtpPort = port,
            SenderEmail = "nguoigui@gmail.com",
            AppPassword = "wrong app pass word",
            ToRecipients = "nguoinhan@gmail.com",
            Subject = "Test Auth Failure",
            Body = "Body"
        };

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SendEmailAsync(model, SecureSocketOptions.None, cts.Token));
        await serverTask;

        Assert.Contains("Xác thực Gmail thất bại", ex.Message);
    }

    private static async Task RunLoopbackSmtpServerAsync(
        TcpListener listener,
        CapturedSmtpTransaction capture,
        bool rejectAuth,
        CancellationToken cancellationToken)
    {
        using var client = await listener.AcceptTcpClientAsync(cancellationToken);
        await using var stream = client.GetStream();
        using var reader = new StreamReader(stream, new UTF8Encoding(false), detectEncodingFromByteOrderMarks: false, leaveOpen: true);
        await using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true)
        {
            NewLine = "\r\n",
            AutoFlush = true
        };

        await writer.WriteLineAsync("220 localhost ESMTP MockSmtpServer");

        var mimeBuilder = new StringBuilder();
        while (!cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync(cancellationToken);
            if (line is null)
            {
                break;
            }

            if (line.StartsWith("EHLO", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("HELO", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("250-localhost");
                await writer.WriteLineAsync("250-PIPELINING");
                await writer.WriteLineAsync("250-SIZE 35882577");
                await writer.WriteLineAsync("250-8BITMIME");
                await writer.WriteLineAsync("250-AUTH PLAIN LOGIN");
                await writer.WriteLineAsync("250 SMTPUTF8");
            }
            else if (line.StartsWith("AUTH PLAIN", StringComparison.OrdinalIgnoreCase))
            {
                if (line.Trim().Equals("AUTH PLAIN", StringComparison.OrdinalIgnoreCase))
                {
                    await writer.WriteLineAsync("334 ");
                    _ = await reader.ReadLineAsync(cancellationToken);
                }

                await writer.WriteLineAsync(rejectAuth
                    ? "535 5.7.8 Username and Password not accepted"
                    : "235 2.7.0 Accepted");
            }
            else if (line.StartsWith("AUTH LOGIN", StringComparison.OrdinalIgnoreCase))
            {
                if (rejectAuth)
                {
                    await writer.WriteLineAsync("535 5.7.8 Username and Password not accepted");
                }
                else
                {
                    await writer.WriteLineAsync("334 VXNlcm5hbWU6");
                    _ = await reader.ReadLineAsync(cancellationToken);
                    await writer.WriteLineAsync("334 UGFzc3dvcmQ6");
                    _ = await reader.ReadLineAsync(cancellationToken);
                    await writer.WriteLineAsync("235 2.7.0 Accepted");
                }
            }
            else if (line.StartsWith("MAIL FROM:", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("250 2.1.0 OK");
            }
            else if (line.StartsWith("RCPT TO:", StringComparison.OrdinalIgnoreCase))
            {
                var start = line.IndexOf('<');
                var end = line.IndexOf('>');
                if (start >= 0 && end > start)
                {
                    capture.EnvelopeRecipients.Add(line[(start + 1)..end]);
                }

                await writer.WriteLineAsync("250 2.1.5 OK");
            }
            else if (line.Equals("DATA", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("354 Start mail input; end with <CRLF>.<CRLF>");
                while (!cancellationToken.IsCancellationRequested)
                {
                    var dataLine = await reader.ReadLineAsync(cancellationToken);
                    if (dataLine is null || dataLine == ".")
                    {
                        break;
                    }

                    if (dataLine.StartsWith("..", StringComparison.Ordinal))
                    {
                        dataLine = dataLine[1..];
                    }

                    mimeBuilder.Append(dataLine).Append("\r\n");
                }

                capture.RawMimeData = mimeBuilder.ToString();
                await writer.WriteLineAsync("250 2.0.0 OK test-queue-id - mock");
            }
            else if (line.Equals("QUIT", StringComparison.OrdinalIgnoreCase))
            {
                await writer.WriteLineAsync("221 2.0.0 Bye");
                break;
            }
            else
            {
                await writer.WriteLineAsync("250 OK");
            }
        }
    }

    private sealed class CapturedSmtpTransaction
    {
        public List<string> EnvelopeRecipients { get; } = [];
        public string RawMimeData { get; set; } = string.Empty;
    }
}
