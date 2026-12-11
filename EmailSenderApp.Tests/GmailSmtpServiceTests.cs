using System.Text;
using EmailSenderApp.Models;
using EmailSenderApp.Services;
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
}
