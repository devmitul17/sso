using System.Net.Mail;
using System.Net;
using System.Net.Mime;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Reflection;

public class EmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;

    public EmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    // This method is called by Identity for sending emails (e.g., 2FA)
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        await SmtpSendEmailAsync(email, subject, htmlMessage);
    }

    public async Task SmtpSendEmailAsync(string email, string subject, string htmlMessage)
    {
        var smtpClient = new SmtpClient
        {
            UseDefaultCredentials = false,
            Host = _configuration["Smtp:Host"] ?? "",
            Port = int.Parse(_configuration["Smtp:Port"]!),
            EnableSsl = true,
            Credentials = new NetworkCredential(_configuration["Smtp:Username"], _configuration["Smtp:Password"]),
            DeliveryMethod = SmtpDeliveryMethod.Network
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_configuration["Smtp:From"] ?? ""),
            Subject = subject,
            IsBodyHtml = true
        };

        mailMessage.To.Add(email);

        // Load embedded image
        var imageStream = await GetResource("email_header.png");
        var inlineLogo = new LinkedResource(imageStream, MediaTypeNames.Image.Png)
        {
            ContentId = "HeaderImage", // This should match {{EmbeddedHeader}} in HTML
            TransferEncoding = TransferEncoding.Base64
        };

        // Replace placeholder in HTML with cid
        string bodyWithImage = htmlMessage.Replace("{{EmbeddedHeader}}", $"cid:{inlineLogo.ContentId}");

        var alternateView = AlternateView.CreateAlternateViewFromString(bodyWithImage, null, MediaTypeNames.Text.Html);
        alternateView.LinkedResources.Add(inlineLogo);

        mailMessage.AlternateViews.Add(alternateView);

        await smtpClient.SendMailAsync(mailMessage);
    }

    private Task<Stream> GetResource(string fileNameWithExtension)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"AuthApp.UI.Resources.{fileNameWithExtension}"; // Adjust this accordingly
        var stream = assembly.GetManifestResourceStream(resourceName);

        if (stream == null)
            throw new FileNotFoundException("Embedded resource not found: " + resourceName);

        return Task.FromResult<Stream>(stream); // Do not dispose the stream here
    }
}
