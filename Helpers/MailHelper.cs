using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace LuuHoaiPhuc.SachOnline.Helpers
{
    public class MailHelper
    {
        public void SendMail(string toEmailAddress, string subject, string content)
        {
            // Lấy thông tin cấu hình từ file Web.config
            var fromEmailAddress = ConfigurationManager.AppSettings["FromEmailAddress"].ToString();
            var fromEmailPassword = ConfigurationManager.AppSettings["FromEmailPassword"].ToString();
            var smtpHost = ConfigurationManager.AppSettings["SMTPHost"].ToString();
            var smtpPort = ConfigurationManager.AppSettings["SMTPPort"].ToString();

            // Kích hoạt SSL để bảo mật
            bool enabledSsl = true;

            // Nội dung email
            string body = content;

            MailMessage message = new MailMessage(new MailAddress(fromEmailAddress, "Sách Online"), new MailAddress(toEmailAddress));
            message.Subject = subject;
            message.IsBodyHtml = true; 
            message.Body = body;

            var client = new SmtpClient();
            client.Credentials = new NetworkCredential(fromEmailAddress, fromEmailPassword);
            client.Host = smtpHost;
            client.EnableSsl = enabledSsl;
            client.Port = !string.IsNullOrEmpty(smtpPort) ? Convert.ToInt32(smtpPort) : 0;

            // Thực hiện gửi mail
            client.Send(message);
        }
    }
}