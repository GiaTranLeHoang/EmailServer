# Chương Trình Gửi Email Tiếng Việt & Tệp Đính Kèm (NT106 - UIT)

Ứng dụng Windows Forms (.NET 10) hỗ trợ gửi email tiếng Việt có dấu (UTF-8) kèm nhiều tệp đính kèm thông qua máy chủ SMTP của Gmail (`smtp.gmail.com`, cổng `587` với `STARTTLS`).

## Tính năng chính

- **Hỗ trợ tiếng Việt chuẩn UTF-8:** Mã hóa đầy đủ dấu tiếng Việt cho tên người gửi (`DisplayName`), tiêu đề (`Subject`), nội dung thư (`Plain Text` hoặc `HTML`) và tên tệp đính kèm có dấu.
- **Đính kèm nhiều tệp:** Cho phép thêm/xóa từng tệp hoặc xóa toàn bộ, tự động kiểm tra tổng dung lượng theo giới hạn **25 MB** của Gmail.
- **Gửi nhiều người nhận:** Hỗ trợ nhập nhiều địa chỉ email ở mục `To`, `CC` và `BCC` (phân tách bằng dấu phẩy `,` hoặc chấm phẩy `;`).
- **Xác thực an toàn qua Gmail App Password:** Sử dụng `STARTTLS` trên cổng `587` (hoặc SSL trên cổng `465`), hỗ trợ ẩn/hiện mật khẩu và tự động bỏ khoảng trắng trong chuỗi App Password 16 ký tự.
- **Gửi bất đồng bộ, Nhật ký SMTP & Lưu log:** Sử dụng `async/await` để giao diện không bị đơ khi gửi, hiển thị log giao thức SMTP (`EHLO`, `STARTTLS`, `AUTH`, `MAIL FROM`, `RCPT TO`, `DATA`, `250 OK`) đã được ẩn thông tin xác thực và cho phép xuất ra tệp `.txt` qua nút **Lưu log (.txt)**.

## Yêu cầu môi trường

- Hệ điều hành: Windows
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (hỗ trợ `net10.0-windows`)
- Thư viện NuGet: `MailKit` (tự động khôi phục khi build)
- Tài khoản Gmail đã bật **Xác minh 2 bước (2-Step Verification)** và có **App Password**

## Hướng dẫn tạo Gmail App Password

Gmail không cho phép đăng nhập SMTP trực tiếp bằng mật khẩu tài khoản Google thông thường. Bạn cần tạo App Password theo các bước sau:

1. Bật **Xác minh 2 bước (2-Step Verification)** cho tài khoản Google của bạn.
2. Truy cập trang quản lý App Passwords: <https://myaccount.google.com/apppasswords>
3. Đặt tên ứng dụng (ví dụ: `NT106-EmailSender`) và nhấn **Create**.
4. Lưu lại chuỗi **16 ký tự** để nhập vào ô **App Password** trên giao diện ứng dụng.

## Hướng dẫn build và chạy chương trình

Mở terminal tại thư mục chứa solution (`EmailTask`) và chạy:

```powershell
dotnet restore EmailSenderApp.slnx
dotnet build EmailSenderApp.slnx -c Release
dotnet test EmailSenderApp.slnx -c Release
dotnet run --project EmailSenderApp/EmailSenderApp.csproj
```

Hoặc mở trực tiếp tệp `EmailSenderApp.slnx` bằng **Visual Studio 2022/2026** và nhấn **Start (F5)**.

## Cấu trúc mã nguồn

```text
EmailTask/
├── EmailSenderApp.slnx
├── .gitignore
├── README.md
├── EmailSenderApp/
│   ├── EmailSenderApp.csproj
│   ├── Program.cs
│   ├── Models/
│   │   └── EmailMessageModel.cs
│   ├── Services/
│   │   ├── EmailSendResult.cs
│   │   └── GmailSmtpService.cs
│   └── Forms/
│       ├── MainForm.cs
│       └── MainForm.Designer.cs
└── EmailSenderApp.Tests/
    ├── EmailSenderApp.Tests.csproj
    └── GmailSmtpServiceTests.cs
```

## Lưu ý bảo mật

- **Không** lưu cứng (hardcode) địa chỉ Gmail hoặc App Password vào mã nguồn trước khi đẩy lên GitHub.
- Nếu bạn đã sử dụng App Password trong phiên OpenSSL hoặc chia sẻ ảnh chụp nhật ký chứa chuỗi Base64, hãy thu hồi (revoke) App Password đó tại <https://myaccount.google.com/apppasswords> sau khi hoàn thành bài nộp.
