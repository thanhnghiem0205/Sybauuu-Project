using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Project.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string email, string subject, string message);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var emailMessage = new MimeMessage();

            // Thay đổi "Shop Điện Tử" thành tên bạn muốn hiển thị ở hộp thư đến khách hàng
            emailMessage.From.Add(new MailboxAddress("Shop Điện Tử Sybauuu", "mnghiem790@gmail.com"));
            emailMessage.To.Add(new MailboxAddress("", email));
            emailMessage.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = htmlMessage };
            emailMessage.Body = bodyBuilder.ToMessageBody();

            using (var client = new SmtpClient())
            {
                // Cấu hình SMTP của Gmail
                // Host: smtp.gmail.com, Port: 587
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                // QUAN TRỌNG: Bạn cần điền Email và "Mật khẩu ứng dụng" của bạn ở đây
                // Mật khẩu ứng dụng lấy tại: https://myaccount.google.com/apppasswords
                await client.AuthenticateAsync("mnghiem790@gmail.com", "xwmxajjultvjkfbu");

                await client.SendAsync(emailMessage);
                await client.DisconnectAsync(true);
            }
        }
    }
}
