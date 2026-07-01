using System.Net;
using System.Net.Mail;

namespace ZealEducationManager.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);
        Task SendPaymentNotificationAsync(string to, string candidateName, decimal amount, string paymentMode);
        Task SendExamNotificationAsync(string to, string candidateName, string examName, DateTime examDate);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettings");
                // Add null checks for fromEmail before using it in MailAddress to fix CS8604
                string fromEmail = emailSettings["FromEmail"];
                if (string.IsNullOrWhiteSpace(fromEmail))
                {
                    throw new Exception("FromEmail is not configured.");
                }
                string fromPassword = emailSettings["FromPassword"];
                string smtpHost = emailSettings["SmtpHost"];
                string? smtpPortString = emailSettings["SmtpPort"];
                if (string.IsNullOrWhiteSpace(smtpPortString))
                {
                    throw new Exception("SMTP port is not configured.");
                }
                int smtpPort = int.Parse(smtpPortString);

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = true;
                    client.Credentials = new NetworkCredential(fromEmail, fromPassword);

                    var mailMessage = new MailMessage
                    {
                        From = new MailAddress(fromEmail),
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = isHtml
                    };

                    mailMessage.To.Add(to);

                    await client.SendMailAsync(mailMessage);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Email sending failed: {ex.Message}");
            }
        }

        public async Task SendPaymentNotificationAsync(string to, string candidateName, decimal amount, string paymentMode)
        {
            string subject = "Payment Confirmation - Zeal Education Manager";
            string body = $@"
                <h2>Payment Confirmation</h2>
                <p>Dear {candidateName},</p>
                <p>Your payment has been successfully recorded.</p>
                <table style='border-collapse: collapse; width: 100%;'>
                    <tr>
                        <td style='border: 1px solid #ddd; padding: 10px;'><strong>Amount Paid:</strong></td>
                        <td style='border: 1px solid #ddd; padding: 10px;'>?{amount}</td>
                    </tr>
                    <tr>
                        <td style='border: 1px solid #ddd; padding: 10px;'><strong>Payment Mode:</strong></td>
                        <td style='border: 1px solid #ddd; padding: 10px;'>{paymentMode}</td>
                    </tr>
                    <tr>
                        <td style='border: 1px solid #ddd; padding: 10px;'><strong>Date:</strong></td>
                        <td style='border: 1px solid #ddd; padding: 10px;'>{DateTime.Now:dd-MMM-yyyy HH:mm:ss}</td>
                    </tr>
                </table>
                <p>Thank you for your payment.</p>
                <p>Best regards,<br/>Zeal Education Manager</p>";

            await SendEmailAsync(to, subject, body);
        }

        public async Task SendExamNotificationAsync(string to, string candidateName, string examName, DateTime examDate)
        {
            string subject = $"Exam Scheduled - {examName}";
            string body = $@"
                <h2>Exam Notification</h2>
                <p>Dear {candidateName},</p>
                <p>Your exam has been scheduled.</p>
                <table style='border-collapse: collapse; width: 100%;'>
                    <tr>
                        <td style='border: 1px solid #ddd; padding: 10px;'><strong>Exam Name:</strong></td>
                        <td style='border: 1px solid #ddd; padding: 10px;'>{examName}</td>
                    </tr>
                    <tr>
                        <td style='border: 1px solid #ddd; padding: 10px;'><strong>Exam Date:</strong></td>
                        <td style='border: 1px solid #ddd; padding: 10px;'>{examDate:dd-MMM-yyyy}</td>
                    </tr>
                    <tr>
                        <td style='border: 1px solid #ddd; padding: 10px;'><strong>Time:</strong></td>
                        <td style='border: 1px solid #ddd; padding: 10px;'>{examDate:HH:mm:ss}</td>
                    </tr>
                </table>
                <p>Please be on time for the exam.</p>
                <p>Best regards,<br/>Zeal Education Manager</p>";

            await SendEmailAsync(to, subject, body);
        }
    }
}