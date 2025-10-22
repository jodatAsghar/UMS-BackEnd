using System.Net;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using MailKit.Net.Smtp;
using UserManag.EFModels;
using UserManag.Utils.Settings;

namespace UserManag.Utils
{
    public interface IEmailUtil
    {
        Task SendResetPasswordLinkEmailAsync(string email, string restLink);
        Task SendEmailAsync(string to, string subject, string body);
    }

    public class EmailUtil : IEmailUtil
    {
        private readonly SMTPServerSettings _smtpServerSettings;
        private readonly UmsContext _context;
        public EmailUtil(
            IOptions<SMTPServerSettings> smtpServerSettings,
            UmsContext context
        )
        {
            _smtpServerSettings = smtpServerSettings.Value;
            _context = context;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            /*var smtpClient = new SmtpClient(_smtpServerSettings.Server)
            {
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Port = _smtpServerSettings.Port,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_smtpServerSettings.User, _smtpServerSettings.Password),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_smtpServerSettings.User),
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };
            ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            mailMessage.To.Add(to);

            await smtpClient.SendMailAsync(mailMessage);*/

            //var message = new MimeMessage();
            //message.From.Add(new MailboxAddress("ITC", _smtpServerSettings.User));
            //message.To.Add(new MailboxAddress("", to));
            //message.Subject = subject;

            //message.Body = new TextPart("html")
            //{
            //    Text = body
            //};

            //using (var client = new SmtpClient())
            //{
            //    //await client.ConnectAsync("smtp.gmail.com", 587, false);

            //    await client.ConnectAsync(_smtpServerSettings.Server, _smtpServerSettings.Port, true);
            //    // Note: only needed if the SMTP server requires authentication
            //    await client.AuthenticateAsync(_smtpServerSettings.User,_smtpServerSettings.Password);

            //    await client.SendAsync(message);
            //    await client.DisconnectAsync(true);
            //}


            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("ITC", _smtpServerSettings.User));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            message.Body = new TextPart("html")
            {
                Text = body
            };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 587, false);

                // Note: only needed if the SMTP server requires authentication
                await client.AuthenticateAsync(_smtpServerSettings.User, _smtpServerSettings.Password);

                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }


        }

        public async Task SendResetPasswordLinkEmailAsync(string email, string restLink)
        {
            var emailTemplate = await _context.EmailTemplates.FirstOrDefaultAsync(x => x.Code == "ResetPassworLink");
            if (emailTemplate != null)
            {
                string emailBody = emailTemplate.Template.Replace("##resetLink##", restLink);
                await SendEmailAsync(email, emailTemplate.Subject, emailBody);
            }
        }
    }
}
