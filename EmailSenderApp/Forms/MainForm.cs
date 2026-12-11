using System.Diagnostics;
using System.Text;
using EmailSenderApp.Models;
using EmailSenderApp.Services;

namespace EmailSenderApp.Forms;

/// <summary>
/// Main Windows Forms window for composing and sending UTF-8 Vietnamese emails with attachments via Gmail SMTP.
/// </summary>
public partial class MainForm : Form
{
    private const string AppPasswordsUrl = "https://myaccount.google.com/apppasswords";
    private readonly GmailSmtpService _emailService = new();
    private readonly List<string> _attachmentPaths = [];
    private bool _isSending;

    public MainForm()
    {
        InitializeComponent();
        UpdateAttachmentSummary();
        ResizeAttachmentColumns();
    }

    private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtAppPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void lnkAppPassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = AppPasswordsUrl,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể mở trình duyệt tới {AppPasswordsUrl}.\nChi tiết: {ex.Message}",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void btnAddAttachment_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn tệp đính kèm",
            Filter = "Tất cả các tệp (*.*)|*.*",
            Multiselect = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var existingSet = new HashSet<string>(_attachmentPaths, StringComparer.OrdinalIgnoreCase);
        var addedCount = 0;

        foreach (var filePath in dialog.FileNames)
        {
            if (existingSet.Add(filePath))
            {
                _attachmentPaths.Add(filePath);
                addedCount++;
            }
        }

        if (addedCount > 0)
        {
            RefreshAttachmentList();
        }
    }

    private void btnRemoveAttachment_Click(object? sender, EventArgs e)
    {
        if (lvAttachments.SelectedItems.Count == 0)
        {
            return;
        }

        var toRemove = lvAttachments.SelectedItems
            .Cast<ListViewItem>()
            .Select(item => item.Tag as string)
            .Where(path => !string.IsNullOrEmpty(path))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        _attachmentPaths.RemoveAll(path => toRemove.Contains(path));
        RefreshAttachmentList();
    }

    private void btnClearAttachments_Click(object? sender, EventArgs e)
    {
        if (_attachmentPaths.Count == 0)
        {
            return;
        }

        _attachmentPaths.Clear();
        RefreshAttachmentList();
    }

    private void btnClearForm_Click(object? sender, EventArgs e)
    {
        txtTo.Clear();
        txtCc.Clear();
        txtBcc.Clear();
        txtSubject.Clear();
        txtBody.Clear();
        chkIsHtml.Checked = false;
        _attachmentPaths.Clear();
        RefreshAttachmentList();
        SetStatus("Đã xóa nội dung thư. Thông tin tài khoản gửi được giữ nguyên.", isError: false);
    }

    private void btnSaveLog_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtLog.Text))
        {
            MessageBox.Show(
                "Chưa có nhật ký SMTP để lưu.",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Lưu nhật ký SMTP",
            Filter = "Tệp văn bản (*.txt)|*.txt|Tất cả các tệp (*.*)|*.*",
            FileName = $"smtp-log-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, txtLog.Text, Encoding.UTF8);
            SetStatus($"Đã lưu nhật ký SMTP tới: {dialog.FileName}", isError: false);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Không thể lưu tệp nhật ký.\nChi tiết: {ex.Message}",
                "Lỗi lưu tệp",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        if (_isSending)
        {
            return;
        }

        var model = new EmailMessageModel
        {
            SmtpHost = txtSmtpHost.Text,
            SmtpPort = (int)numSmtpPort.Value,
            SenderEmail = txtSenderEmail.Text,
            SenderName = txtSenderName.Text,
            AppPassword = txtAppPassword.Text,
            ToRecipients = txtTo.Text,
            CcRecipients = txtCc.Text,
            BccRecipients = txtBcc.Text,
            Subject = txtSubject.Text,
            Body = txtBody.Text,
            IsHtml = chkIsHtml.Checked,
            AttachmentPaths = [.. _attachmentPaths]
        };

        SetBusyState(true);
        SetStatus($"Đang kết nối tới {model.SmtpHost.Trim()}:{model.SmtpPort} và gửi email...", isError: false);
        AppendLog($"[{DateTime.Now:HH:mm:ss}] Bắt đầu gửi email tới: {model.ToRecipients.Trim()} | Tiêu đề: {model.Subject.Trim()}");

        try
        {
            var result = await _emailService.SendEmailAsync(model);
            AppendLog(result.RedactedProtocolLog);
            AppendLog($"[{DateTime.Now:HH:mm:ss}] THÀNH CÔNG: {result.ServerResponse}");
            AppendLog(new string('-', 72));

            SetStatus($"Gửi email thành công ({result.ServerResponse}).", isError: false);
            MessageBox.Show(
                $"Email đã được gửi thành công!\nPhản hồi từ máy chủ: {result.ServerResponse}",
                "Gửi Email Thành Công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] LỖI DỮ LIỆU: {ex.Message}");
            AppendLog(new string('-', 72));
            SetStatus(ex.Message, isError: true);
            MessageBox.Show(ex.Message, "Thiếu hoặc sai thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] THẤT BẠI: {ex.Message}");
            AppendLog(new string('-', 72));
            SetStatus(ex.Message, isError: true);
            MessageBox.Show(ex.Message, "Gửi Email Thất Bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void lvAttachments_ClientSizeChanged(object? sender, EventArgs e)
    {
        ResizeAttachmentColumns();
    }

    private void RefreshAttachmentList()
    {
        lvAttachments.BeginUpdate();
        try
        {
            lvAttachments.Items.Clear();
            foreach (var path in _attachmentPaths)
            {
                var info = new FileInfo(path);
                var sizeText = info.Exists ? GmailSmtpService.FormatFileSize(info.Length) : "Không tìm thấy";
                var item = new ListViewItem([info.Name, sizeText, path])
                {
                    Tag = path
                };
                lvAttachments.Items.Add(item);
            }
        }
        finally
        {
            lvAttachments.EndUpdate();
        }

        UpdateAttachmentSummary();
    }

    private void UpdateAttachmentSummary()
    {
        if (_attachmentPaths.Count == 0)
        {
            lblAttachmentSummary.ForeColor = Color.DimGray;
            lblAttachmentSummary.Text = "Chưa chọn tệp đính kèm (0 B / 25 MB)";
            return;
        }

        long totalBytes = 0;
        var missingCount = 0;
        foreach (var path in _attachmentPaths)
        {
            var info = new FileInfo(path);
            if (info.Exists)
            {
                totalBytes += info.Length;
            }
            else
            {
                missingCount++;
            }
        }

        var exceedsLimit = totalBytes > GmailSmtpService.MaxTotalAttachmentBytes;
        lblAttachmentSummary.ForeColor = (exceedsLimit || missingCount > 0) ? Color.Firebrick : Color.DimGray;

        var summary = $"Đã chọn {_attachmentPaths.Count} tệp ({GmailSmtpService.FormatFileSize(totalBytes)} / 25 MB)";
        if (exceedsLimit)
        {
            summary += " — Vượt giới hạn 25 MB của Gmail!";
        }
        else if (missingCount > 0)
        {
            summary += $" — Có {missingCount} tệp không còn tồn tại!";
        }

        lblAttachmentSummary.Text = summary;
    }

    private void ResizeAttachmentColumns()
    {
        if (lvAttachments.Columns.Count < 3)
        {
            return;
        }

        var available = lvAttachments.ClientSize.Width - colFileName.Width - colFileSize.Width - 4;
        if (available > 160)
        {
            colFilePath.Width = available;
        }
    }

    private void SetBusyState(bool busy)
    {
        _isSending = busy;
        prgSending.Visible = busy;
        btnSend.Enabled = !busy;
        btnClearForm.Enabled = !busy;
        btnSaveLog.Enabled = !busy;
        grpAccount.Enabled = !busy;
        grpContent.Enabled = !busy;
        grpAttachments.Enabled = !busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void SetStatus(string message, bool isError)
    {
        lblStatus.ForeColor = isError ? Color.Firebrick : Color.FromArgb(40, 60, 88);
        lblStatus.Text = message;
    }

    private void AppendLog(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        if (txtLog.TextLength > 0)
        {
            txtLog.AppendText(Environment.NewLine);
        }

        txtLog.AppendText(text);
    }
}
