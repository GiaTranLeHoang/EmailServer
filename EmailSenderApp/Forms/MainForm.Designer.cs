#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace EmailSenderApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private TableLayoutPanel tlpRoot = null!;
    private Panel pnlHeader = null!;
    private Label lblHeaderTitle = null!;
    private Label lblHeaderSubtitle = null!;

    private GroupBox grpAccount = null!;
    private TableLayoutPanel tlpAccount = null!;
    private Label lblSenderEmail = null!;
    private TextBox txtSenderEmail = null!;
    private Label lblSenderName = null!;
    private TextBox txtSenderName = null!;
    private Label lblAppPassword = null!;
    private TableLayoutPanel tlpPassword = null!;
    private TextBox txtAppPassword = null!;
    private CheckBox chkShowPassword = null!;
    private LinkLabel lnkAppPassword = null!;
    private Label lblSmtpServer = null!;
    private TableLayoutPanel tlpSmtp = null!;
    private TextBox txtSmtpHost = null!;
    private Label lblPortSeparator = null!;
    private NumericUpDown numSmtpPort = null!;

    private GroupBox grpContent = null!;
    private TableLayoutPanel tlpContent = null!;
    private Label lblTo = null!;
    private TextBox txtTo = null!;
    private Label lblCc = null!;
    private TableLayoutPanel tlpCcBcc = null!;
    private TextBox txtCc = null!;
    private Label lblBcc = null!;
    private TextBox txtBcc = null!;
    private Label lblSubject = null!;
    private TableLayoutPanel tlpSubject = null!;
    private TextBox txtSubject = null!;
    private CheckBox chkIsHtml = null!;
    private Label lblBody = null!;
    private TextBox txtBody = null!;

    private GroupBox grpAttachments = null!;
    private TableLayoutPanel tlpAttachments = null!;
    private ListView lvAttachments = null!;
    private ColumnHeader colFileName = null!;
    private ColumnHeader colFileSize = null!;
    private ColumnHeader colFilePath = null!;
    private FlowLayoutPanel flpAttachmentButtons = null!;
    private Button btnAddAttachment = null!;
    private Button btnRemoveAttachment = null!;
    private Button btnClearAttachments = null!;
    private Label lblAttachmentSummary = null!;

    private TableLayoutPanel tlpActions = null!;
    private Button btnSend = null!;
    private Button btnClearForm = null!;
    private Button btnSaveLog = null!;
    private ProgressBar prgSending = null!;
    private Label lblStatus = null!;

    private GroupBox grpLog = null!;
    private TextBox txtLog = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        tlpRoot = new TableLayoutPanel();
        pnlHeader = new Panel();
        lblHeaderTitle = new Label();
        lblHeaderSubtitle = new Label();

        grpAccount = new GroupBox();
        tlpAccount = new TableLayoutPanel();
        lblSenderEmail = new Label();
        txtSenderEmail = new TextBox();
        lblSenderName = new Label();
        txtSenderName = new TextBox();
        lblAppPassword = new Label();
        tlpPassword = new TableLayoutPanel();
        txtAppPassword = new TextBox();
        chkShowPassword = new CheckBox();
        lnkAppPassword = new LinkLabel();
        lblSmtpServer = new Label();
        tlpSmtp = new TableLayoutPanel();
        txtSmtpHost = new TextBox();
        lblPortSeparator = new Label();
        numSmtpPort = new NumericUpDown();

        grpContent = new GroupBox();
        tlpContent = new TableLayoutPanel();
        lblTo = new Label();
        txtTo = new TextBox();
        lblCc = new Label();
        tlpCcBcc = new TableLayoutPanel();
        txtCc = new TextBox();
        lblBcc = new Label();
        txtBcc = new TextBox();
        lblSubject = new Label();
        tlpSubject = new TableLayoutPanel();
        txtSubject = new TextBox();
        chkIsHtml = new CheckBox();
        lblBody = new Label();
        txtBody = new TextBox();

        grpAttachments = new GroupBox();
        tlpAttachments = new TableLayoutPanel();
        lvAttachments = new ListView();
        colFileName = new ColumnHeader();
        colFileSize = new ColumnHeader();
        colFilePath = new ColumnHeader();
        flpAttachmentButtons = new FlowLayoutPanel();
        btnAddAttachment = new Button();
        btnRemoveAttachment = new Button();
        btnClearAttachments = new Button();
        lblAttachmentSummary = new Label();

        tlpActions = new TableLayoutPanel();
        btnSend = new Button();
        btnClearForm = new Button();
        btnSaveLog = new Button();
        prgSending = new ProgressBar();
        lblStatus = new Label();

        grpLog = new GroupBox();
        txtLog = new TextBox();

        tlpRoot.SuspendLayout();
        pnlHeader.SuspendLayout();
        grpAccount.SuspendLayout();
        tlpAccount.SuspendLayout();
        tlpPassword.SuspendLayout();
        tlpSmtp.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numSmtpPort).BeginInit();
        grpContent.SuspendLayout();
        tlpContent.SuspendLayout();
        tlpCcBcc.SuspendLayout();
        tlpSubject.SuspendLayout();
        grpAttachments.SuspendLayout();
        tlpAttachments.SuspendLayout();
        flpAttachmentButtons.SuspendLayout();
        tlpActions.SuspendLayout();
        grpLog.SuspendLayout();
        SuspendLayout();

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(247, 249, 252);
        ClientSize = new Size(920, 780);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(860, 720);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gửi Email Tiếng Việt & Tệp Đính Kèm - Gmail SMTP (NT106)";

        // tlpRoot
        tlpRoot.ColumnCount = 1;
        tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpRoot.Controls.Add(pnlHeader, 0, 0);
        tlpRoot.Controls.Add(grpAccount, 0, 1);
        tlpRoot.Controls.Add(grpContent, 0, 2);
        tlpRoot.Controls.Add(grpAttachments, 0, 3);
        tlpRoot.Controls.Add(tlpActions, 0, 4);
        tlpRoot.Controls.Add(grpLog, 0, 5);
        tlpRoot.Dock = DockStyle.Fill;
        tlpRoot.Padding = new Padding(12, 10, 12, 10);
        tlpRoot.RowCount = 6;
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));

        // pnlHeader
        pnlHeader.AutoSize = true;
        pnlHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlHeader.BackColor = Color.FromArgb(232, 241, 252);
        pnlHeader.Controls.Add(lblHeaderSubtitle);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = DockStyle.Fill;
        pnlHeader.Margin = new Padding(0, 0, 0, 8);
        pnlHeader.Padding = new Padding(12, 8, 12, 8);

        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Dock = DockStyle.Top;
        lblHeaderTitle.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblHeaderTitle.ForeColor = Color.FromArgb(16, 62, 118);
        lblHeaderTitle.Text = "Chương Trình Gửi Email Tiếng Việt & Tệp Đính Kèm (Gmail SMTP)";

        lblHeaderSubtitle.AutoSize = true;
        lblHeaderSubtitle.Dock = DockStyle.Top;
        lblHeaderSubtitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblHeaderSubtitle.ForeColor = Color.FromArgb(55, 82, 115);
        lblHeaderSubtitle.Text = "Hỗ trợ UTF-8 đầy đủ (tiêu đề, nội dung, tên tệp có dấu) qua STARTTLS :587 với Gmail App Password.";

        // grpAccount
        grpAccount.AutoSize = true;
        grpAccount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpAccount.Controls.Add(tlpAccount);
        grpAccount.Dock = DockStyle.Fill;
        grpAccount.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpAccount.ForeColor = Color.FromArgb(28, 42, 62);
        grpAccount.Margin = new Padding(0, 0, 0, 6);
        grpAccount.Padding = new Padding(8, 4, 8, 6);
        grpAccount.Text = "1. Tài khoản Gmail gửi";

        // tlpAccount
        tlpAccount.AutoSize = true;
        tlpAccount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpAccount.ColumnCount = 4;
        tlpAccount.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpAccount.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        tlpAccount.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpAccount.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        tlpAccount.Controls.Add(lblSenderEmail, 0, 0);
        tlpAccount.Controls.Add(txtSenderEmail, 1, 0);
        tlpAccount.Controls.Add(lblSenderName, 2, 0);
        tlpAccount.Controls.Add(txtSenderName, 3, 0);
        tlpAccount.Controls.Add(lblAppPassword, 0, 1);
        tlpAccount.Controls.Add(tlpPassword, 1, 1);
        tlpAccount.Controls.Add(lblSmtpServer, 2, 1);
        tlpAccount.Controls.Add(tlpSmtp, 3, 1);
        tlpAccount.Dock = DockStyle.Fill;
        tlpAccount.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        tlpAccount.RowCount = 2;
        tlpAccount.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpAccount.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        lblSenderEmail.Anchor = AnchorStyles.Left;
        lblSenderEmail.AutoSize = true;
        lblSenderEmail.Margin = new Padding(2, 6, 8, 6);
        lblSenderEmail.Text = "Email gửi:";

        txtSenderEmail.Dock = DockStyle.Fill;
        txtSenderEmail.Margin = new Padding(2, 4, 14, 4);
        txtSenderEmail.Name = "txtSenderEmail";
        txtSenderEmail.PlaceholderText = "your.email@gmail.com";

        lblSenderName.Anchor = AnchorStyles.Left;
        lblSenderName.AutoSize = true;
        lblSenderName.Margin = new Padding(2, 6, 8, 6);
        lblSenderName.Text = "Tên hiển thị:";

        txtSenderName.Dock = DockStyle.Fill;
        txtSenderName.Margin = new Padding(2, 4, 2, 4);
        txtSenderName.Name = "txtSenderName";
        txtSenderName.PlaceholderText = "VD: Nguyễn Văn A";

        lblAppPassword.Anchor = AnchorStyles.Left;
        lblAppPassword.AutoSize = true;
        lblAppPassword.Margin = new Padding(2, 6, 8, 4);
        lblAppPassword.Text = "App Password:";

        tlpPassword.AutoSize = true;
        tlpPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpPassword.ColumnCount = 3;
        tlpPassword.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpPassword.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpPassword.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpPassword.Controls.Add(txtAppPassword, 0, 0);
        tlpPassword.Controls.Add(chkShowPassword, 1, 0);
        tlpPassword.Controls.Add(lnkAppPassword, 2, 0);
        tlpPassword.Dock = DockStyle.Fill;
        tlpPassword.Margin = new Padding(2, 2, 14, 2);
        tlpPassword.RowCount = 1;
        tlpPassword.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        txtAppPassword.Dock = DockStyle.Fill;
        txtAppPassword.Margin = new Padding(0, 2, 6, 2);
        txtAppPassword.Name = "txtAppPassword";
        txtAppPassword.PlaceholderText = "Nhập 16 ký tự App Password";
        txtAppPassword.UseSystemPasswordChar = true;

        chkShowPassword.Anchor = AnchorStyles.Left;
        chkShowPassword.AutoSize = true;
        chkShowPassword.Margin = new Padding(0, 4, 8, 2);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Text = "Hiện";
        chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

        lnkAppPassword.Anchor = AnchorStyles.Left;
        lnkAppPassword.AutoSize = true;
        lnkAppPassword.Margin = new Padding(0, 5, 0, 2);
        lnkAppPassword.Text = "Tạo App Password";
        lnkAppPassword.LinkClicked += lnkAppPassword_LinkClicked;

        lblSmtpServer.Anchor = AnchorStyles.Left;
        lblSmtpServer.AutoSize = true;
        lblSmtpServer.Margin = new Padding(2, 6, 8, 4);
        lblSmtpServer.Text = "SMTP Host / Port:";

        tlpSmtp.AutoSize = true;
        tlpSmtp.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpSmtp.ColumnCount = 3;
        tlpSmtp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSmtp.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpSmtp.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpSmtp.Controls.Add(txtSmtpHost, 0, 0);
        tlpSmtp.Controls.Add(lblPortSeparator, 1, 0);
        tlpSmtp.Controls.Add(numSmtpPort, 2, 0);
        tlpSmtp.Dock = DockStyle.Fill;
        tlpSmtp.Margin = new Padding(2, 2, 2, 2);
        tlpSmtp.RowCount = 1;
        tlpSmtp.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        txtSmtpHost.Dock = DockStyle.Fill;
        txtSmtpHost.Margin = new Padding(0, 2, 4, 2);
        txtSmtpHost.Name = "txtSmtpHost";
        txtSmtpHost.Text = "smtp.gmail.com";

        lblPortSeparator.Anchor = AnchorStyles.Left;
        lblPortSeparator.AutoSize = true;
        lblPortSeparator.Margin = new Padding(2, 5, 4, 2);
        lblPortSeparator.Text = ":";

        numSmtpPort.Margin = new Padding(0, 2, 0, 2);
        numSmtpPort.Maximum = 65535;
        numSmtpPort.Minimum = 1;
        numSmtpPort.Name = "numSmtpPort";
        numSmtpPort.Size = new Size(76, 24);
        numSmtpPort.Value = 587;

        // grpContent
        grpContent.Controls.Add(tlpContent);
        grpContent.Dock = DockStyle.Fill;
        grpContent.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpContent.ForeColor = Color.FromArgb(28, 42, 62);
        grpContent.Margin = new Padding(0, 0, 0, 6);
        grpContent.Padding = new Padding(8, 4, 8, 6);
        grpContent.Text = "2. Nội dung Email";

        tlpContent.ColumnCount = 2;
        tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpContent.Controls.Add(lblTo, 0, 0);
        tlpContent.Controls.Add(txtTo, 1, 0);
        tlpContent.Controls.Add(lblCc, 0, 1);
        tlpContent.Controls.Add(tlpCcBcc, 1, 1);
        tlpContent.Controls.Add(lblSubject, 0, 2);
        tlpContent.Controls.Add(tlpSubject, 1, 2);
        tlpContent.Controls.Add(lblBody, 0, 3);
        tlpContent.Controls.Add(txtBody, 1, 3);
        tlpContent.Dock = DockStyle.Fill;
        tlpContent.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        tlpContent.RowCount = 4;
        tlpContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        lblTo.Anchor = AnchorStyles.Left;
        lblTo.AutoSize = true;
        lblTo.Margin = new Padding(2, 6, 8, 4);
        lblTo.Text = "Người nhận (To):";

        txtTo.Dock = DockStyle.Fill;
        txtTo.Margin = new Padding(2, 3, 2, 3);
        txtTo.Name = "txtTo";
        txtTo.PlaceholderText = "nguoinhan1@gmail.com, nguoinhan2@uit.edu.vn";

        lblCc.Anchor = AnchorStyles.Left;
        lblCc.AutoSize = true;
        lblCc.Margin = new Padding(2, 6, 8, 4);
        lblCc.Text = "Đồng gửi (CC):";

        tlpCcBcc.AutoSize = true;
        tlpCcBcc.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpCcBcc.ColumnCount = 3;
        tlpCcBcc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpCcBcc.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpCcBcc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpCcBcc.Controls.Add(txtCc, 0, 0);
        tlpCcBcc.Controls.Add(lblBcc, 1, 0);
        tlpCcBcc.Controls.Add(txtBcc, 2, 0);
        tlpCcBcc.Dock = DockStyle.Fill;
        tlpCcBcc.Margin = new Padding(2, 1, 2, 1);
        tlpCcBcc.RowCount = 1;
        tlpCcBcc.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        txtCc.Dock = DockStyle.Fill;
        txtCc.Margin = new Padding(0, 2, 0, 2);
        txtCc.Name = "txtCc";
        txtCc.PlaceholderText = "Tùy chọn, nhiều email cách nhau bằng dấu phẩy";

        lblBcc.Anchor = AnchorStyles.Left;
        lblBcc.AutoSize = true;
        lblBcc.Margin = new Padding(10, 4, 6, 4);
        lblBcc.Text = "BCC:";

        txtBcc.Dock = DockStyle.Fill;
        txtBcc.Margin = new Padding(0, 2, 0, 2);
        txtBcc.Name = "txtBcc";
        txtBcc.PlaceholderText = "Tùy chọn, ẩn danh sách người nhận";

        lblSubject.Anchor = AnchorStyles.Left;
        lblSubject.AutoSize = true;
        lblSubject.Margin = new Padding(2, 6, 8, 4);
        lblSubject.Text = "Tiêu đề:";

        tlpSubject.AutoSize = true;
        tlpSubject.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpSubject.ColumnCount = 2;
        tlpSubject.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSubject.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpSubject.Controls.Add(txtSubject, 0, 0);
        tlpSubject.Controls.Add(chkIsHtml, 1, 0);
        tlpSubject.Dock = DockStyle.Fill;
        tlpSubject.Margin = new Padding(2, 1, 2, 1);
        tlpSubject.RowCount = 1;
        tlpSubject.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        txtSubject.Dock = DockStyle.Fill;
        txtSubject.Margin = new Padding(0, 2, 10, 2);
        txtSubject.Name = "txtSubject";
        txtSubject.PlaceholderText = "Nhập tiêu đề email tiếng Việt có dấu...";

        chkIsHtml.Anchor = AnchorStyles.Left;
        chkIsHtml.AutoSize = true;
        chkIsHtml.Margin = new Padding(0, 4, 0, 2);
        chkIsHtml.Name = "chkIsHtml";
        chkIsHtml.Text = "Gửi nội dung dạng HTML";

        lblBody.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblBody.AutoSize = true;
        lblBody.Margin = new Padding(2, 6, 8, 4);
        lblBody.Text = "Nội dung:";

        txtBody.AcceptsReturn = true;
        txtBody.Dock = DockStyle.Fill;
        txtBody.Margin = new Padding(2, 4, 2, 2);
        txtBody.Multiline = true;
        txtBody.Name = "txtBody";
        txtBody.PlaceholderText = "Nhập nội dung email tiếng Việt có dấu...";
        txtBody.ScrollBars = ScrollBars.Vertical;

        // grpAttachments
        grpAttachments.AutoSize = true;
        grpAttachments.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        grpAttachments.Controls.Add(tlpAttachments);
        grpAttachments.Dock = DockStyle.Fill;
        grpAttachments.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpAttachments.ForeColor = Color.FromArgb(28, 42, 62);
        grpAttachments.Margin = new Padding(0, 0, 0, 6);
        grpAttachments.Padding = new Padding(8, 4, 8, 6);
        grpAttachments.Text = "3. Tệp đính kèm (tối đa 25 MB)";

        tlpAttachments.AutoSize = true;
        tlpAttachments.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpAttachments.ColumnCount = 2;
        tlpAttachments.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpAttachments.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpAttachments.Controls.Add(lvAttachments, 0, 0);
        tlpAttachments.Controls.Add(flpAttachmentButtons, 1, 0);
        tlpAttachments.Controls.Add(lblAttachmentSummary, 0, 1);
        tlpAttachments.SetColumnSpan(lblAttachmentSummary, 2);
        tlpAttachments.Dock = DockStyle.Fill;
        tlpAttachments.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        tlpAttachments.RowCount = 2;
        tlpAttachments.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpAttachments.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        lvAttachments.Columns.AddRange([colFileName, colFileSize, colFilePath]);
        lvAttachments.Dock = DockStyle.Fill;
        lvAttachments.FullRowSelect = true;
        lvAttachments.GridLines = true;
        lvAttachments.Height = 92;
        lvAttachments.Margin = new Padding(2, 4, 8, 4);
        lvAttachments.MinimumSize = new Size(0, 88);
        lvAttachments.View = View.Details;
        lvAttachments.ClientSizeChanged += lvAttachments_ClientSizeChanged;

        colFileName.Text = "Tên tệp";
        colFileName.Width = 230;

        colFileSize.Text = "Kích thước";
        colFileSize.Width = 95;

        colFilePath.Text = "Đường dẫn";
        colFilePath.Width = 410;

        flpAttachmentButtons.AutoSize = true;
        flpAttachmentButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpAttachmentButtons.Controls.Add(btnAddAttachment);
        flpAttachmentButtons.Controls.Add(btnRemoveAttachment);
        flpAttachmentButtons.Controls.Add(btnClearAttachments);
        flpAttachmentButtons.FlowDirection = FlowDirection.TopDown;
        flpAttachmentButtons.Margin = new Padding(0, 2, 2, 2);
        flpAttachmentButtons.WrapContents = false;

        btnAddAttachment.Margin = new Padding(0, 0, 0, 4);
        btnAddAttachment.Size = new Size(122, 28);
        btnAddAttachment.Text = "Thêm tệp...";
        btnAddAttachment.UseVisualStyleBackColor = true;
        btnAddAttachment.Click += btnAddAttachment_Click;

        btnRemoveAttachment.Margin = new Padding(0, 0, 0, 4);
        btnRemoveAttachment.Size = new Size(122, 28);
        btnRemoveAttachment.Text = "Xóa tệp chọn";
        btnRemoveAttachment.UseVisualStyleBackColor = true;
        btnRemoveAttachment.Click += btnRemoveAttachment_Click;

        btnClearAttachments.Margin = new Padding(0);
        btnClearAttachments.Size = new Size(122, 28);
        btnClearAttachments.Text = "Xóa tất cả";
        btnClearAttachments.UseVisualStyleBackColor = true;
        btnClearAttachments.Click += btnClearAttachments_Click;

        lblAttachmentSummary.AutoSize = true;
        lblAttachmentSummary.Font = new Font("Segoe UI", 8.75F, FontStyle.Regular, GraphicsUnit.Point);
        lblAttachmentSummary.ForeColor = Color.DimGray;
        lblAttachmentSummary.Margin = new Padding(2, 2, 2, 0);
        lblAttachmentSummary.Text = "Chưa chọn tệp đính kèm (0 B / 25 MB)";

        // tlpActions
        tlpActions.AutoSize = true;
        tlpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tlpActions.ColumnCount = 5;
        tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpActions.Controls.Add(btnSend, 0, 0);
        tlpActions.Controls.Add(btnClearForm, 1, 0);
        tlpActions.Controls.Add(btnSaveLog, 2, 0);
        tlpActions.Controls.Add(prgSending, 3, 0);
        tlpActions.Controls.Add(lblStatus, 4, 0);
        tlpActions.Dock = DockStyle.Fill;
        tlpActions.Margin = new Padding(0, 2, 0, 6);
        tlpActions.RowCount = 1;
        tlpActions.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        btnSend.BackColor = Color.FromArgb(0, 103, 192);
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnSend.ForeColor = Color.White;
        btnSend.Margin = new Padding(0, 0, 8, 0);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(138, 34);
        btnSend.Text = "Gửi Email";
        btnSend.UseVisualStyleBackColor = false;
        btnSend.Click += btnSend_Click;

        btnClearForm.Margin = new Padding(0, 0, 8, 0);
        btnClearForm.Name = "btnClearForm";
        btnClearForm.Size = new Size(124, 34);
        btnClearForm.Text = "Xóa nội dung";
        btnClearForm.UseVisualStyleBackColor = true;
        btnClearForm.Click += btnClearForm_Click;

        btnSaveLog.Margin = new Padding(0, 0, 10, 0);
        btnSaveLog.Name = "btnSaveLog";
        btnSaveLog.Size = new Size(120, 34);
        btnSaveLog.Text = "Lưu log (.txt)";
        btnSaveLog.UseVisualStyleBackColor = true;
        btnSaveLog.Click += btnSaveLog_Click;

        prgSending.Anchor = AnchorStyles.Left;
        prgSending.Margin = new Padding(0, 0, 10, 0);
        prgSending.MarqueeAnimationSpeed = 28;
        prgSending.Size = new Size(120, 18);
        prgSending.Style = ProgressBarStyle.Marquee;
        prgSending.Visible = false;

        lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoEllipsis = true;
        lblStatus.ForeColor = Color.FromArgb(40, 60, 88);
        lblStatus.Margin = new Padding(0, 4, 0, 4);
        lblStatus.Text = "Sẵn sàng gửi email qua smtp.gmail.com:587 (STARTTLS).";

        // grpLog
        grpLog.Controls.Add(txtLog);
        grpLog.Dock = DockStyle.Fill;
        grpLog.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        grpLog.ForeColor = Color.FromArgb(28, 42, 62);
        grpLog.Margin = new Padding(0);
        grpLog.Padding = new Padding(8, 4, 8, 8);
        grpLog.Text = "4. Nhật ký gửi (SMTP Log)";

        txtLog.BackColor = Color.FromArgb(245, 247, 250);
        txtLog.Dock = DockStyle.Fill;
        txtLog.Font = new Font("Consolas", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        txtLog.ForeColor = Color.FromArgb(30, 35, 42);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;

        Controls.Add(tlpRoot);

        tlpRoot.ResumeLayout(false);
        tlpRoot.PerformLayout();
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        grpAccount.ResumeLayout(false);
        grpAccount.PerformLayout();
        tlpAccount.ResumeLayout(false);
        tlpAccount.PerformLayout();
        tlpPassword.ResumeLayout(false);
        tlpPassword.PerformLayout();
        tlpSmtp.ResumeLayout(false);
        tlpSmtp.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numSmtpPort).EndInit();
        grpContent.ResumeLayout(false);
        tlpContent.ResumeLayout(false);
        tlpContent.PerformLayout();
        tlpCcBcc.ResumeLayout(false);
        tlpCcBcc.PerformLayout();
        tlpSubject.ResumeLayout(false);
        tlpSubject.PerformLayout();
        grpAttachments.ResumeLayout(false);
        grpAttachments.PerformLayout();
        tlpAttachments.ResumeLayout(false);
        tlpAttachments.PerformLayout();
        flpAttachmentButtons.ResumeLayout(false);
        tlpActions.ResumeLayout(false);
        tlpActions.PerformLayout();
        grpLog.ResumeLayout(false);
        grpLog.PerformLayout();
        ResumeLayout(false);
    }
}
