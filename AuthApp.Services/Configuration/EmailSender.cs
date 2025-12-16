using AuthApp.Core.Consts;
using AuthApp.DBL.DbContextConfiguration;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Reflection;
using System.Threading.Tasks;

namespace AuthApp.Services.Common
{
    /// <summary>
    /// Email sender service
    /// </summary>
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly IHostEnvironment _environment;

        /// <summary>
        /// EmailSender constructor
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="dbContext"></param>
        public EmailSender(IConfiguration configuration, IHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }
        /// <summary>
        /// Send email
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="htmlMessage"></param>
        /// <returns></returns>
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            await SmtpSendEmailAsync(email, subject, htmlMessage);
        }
        /// <summary>
        /// Send email using SMTP with embedded image
        /// </summary>
        /// <param name="email"></param>
        /// <param name="subject"></param>
        /// <param name="htmlMessage"></param>
        /// <returns></returns>
        private async Task SmtpSendEmailAsync(string email, string subject, string htmlMessage)
        {
            var smtpClient = new SmtpClient
            {
                Host = _configuration["EmailSettings:Smtp:Host"] ?? "",
                Port = int.Parse(_configuration["EmailSettings:Smtp:Port"]!),
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    _configuration["EmailSettings:Username"],
                    _configuration["EmailSettings:Password"])
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_configuration["EmailSettings:From"] ?? ""),
                Subject = subject,
                IsBodyHtml = true
            };
            mailMessage.To.Add(email);

            // Load the image
            var imageStream = await GetResource("email_header.png");
            var inlineLogo = new LinkedResource(imageStream, MediaTypeNames.Image.Png)
            {
                ContentId = "HeaderImage", // must match the cid in HTML exactly
                TransferEncoding = TransferEncoding.Base64
            };

            // Create AlternateView
            var alternateView = AlternateView.CreateAlternateViewFromString(htmlMessage, null, MediaTypeNames.Text.Html);
            alternateView.LinkedResources.Add(inlineLogo);

            // Add AlternateView to MailMessage
            mailMessage.AlternateViews.Clear();
            mailMessage.AlternateViews.Add(alternateView);

            await smtpClient.SendMailAsync(mailMessage);
        }
        /// <summary>
        /// Get embedded resource stream
        /// </summary>
        /// <param name="fileNameWithExtension"></param>
        /// <returns></returns>
        /// <exception cref="FileNotFoundException"></exception>
        private Task<Stream> GetResource(string fileNameWithExtension)
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceName = $"AuthApp.Services.Resources.{fileNameWithExtension}";
            var stream = assembly.GetManifestResourceStream(resourceName);

            if (stream == null)
                throw new FileNotFoundException("Embedded resource not found: " + resourceName);

            return Task.FromResult<Stream>(stream); // Do NOT dispose here
        }
    }
}