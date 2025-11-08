using System;
using System.IO;
using System.Net.Mail;
using System.Web.Mvc;
using LuuHoaiPhuc.SachOnline.Models;

namespace LuuHoaiPhuc.SachOnline.Controllers
{
    public class FindAndMailController : Controller
    {
       
        public ActionResult SendMail()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SendMail(Mail mail)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var fromEmail = "phuc103hvn@gmail.com";   
                    var fromPassword = "gcaa jrkd wncg frld"; 

                    var smtpClient = new SmtpClient("smtp.gmail.com", 587)
                    {
                        Credentials = new System.Net.NetworkCredential(fromEmail, fromPassword),
                        EnableSsl = true 
                    };
                    smtpClient.TargetName = "smtps.gmail.com";
                    MailMessage message = new MailMessage();
                    message.From = new MailAddress(fromEmail);
                    message.To.Add(mail.To);
                    message.Subject = mail.Subject;
                    message.Body = mail.Notes;
                    message.IsBodyHtml = true;

                    if (mail.Attachment != null && mail.Attachment.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(mail.Attachment.FileName);
                        message.Attachments.Add(new Attachment(mail.Attachment.InputStream, fileName));
                    }

                    smtpClient.Send(message);

                    ViewBag.Message = "Gửi email thành công!";
                }
                catch (Exception ex)
                {
                    ViewBag.Message = "Có lỗi khi gửi email: " + ex.Message;
                }
            }
            return View(mail);
        }
    }
}