using System;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace ZipTool.Core.Outputs
{
    public sealed class SmtpOutputProvider : IOutputProvider
    {
        public void Publish(Core.CommandLineOptions options, string zipPath)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(zipPath)) throw new ArgumentNullException(nameof(zipPath));
            if (!File.Exists(zipPath)) throw new FileNotFoundException("Created zip not found", zipPath);

            if (string.IsNullOrWhiteSpace(options.SmtpHost) || string.IsNullOrWhiteSpace(options.SmtpFrom) || string.IsNullOrWhiteSpace(options.SmtpTo))
                throw new ArgumentException("SMTP host, from, and to are required for SMTP output");

            using var message = new MailMessage(options.SmtpFrom, options.SmtpTo)
            {
                Subject = "ZipTool generated file",
                Body = "Please find the attached zip file.",
            };
            message.Attachments.Add(new Attachment(zipPath));

            var client = new SmtpClient(options.SmtpHost, options.SmtpPort)
            {
                EnableSsl = options.SmtpUseSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
            };

            if (!string.IsNullOrWhiteSpace(options.SmtpUser) && !string.IsNullOrWhiteSpace(options.SmtpPassword))
            {
                client.Credentials = new NetworkCredential(options.SmtpUser, options.SmtpPassword);
            }

            Console.WriteLine($"Sending email from {options.SmtpFrom} to {options.SmtpTo} via {options.SmtpHost}:{options.SmtpPort}");
            client.Send(message);
            Console.WriteLine("SMTP send complete.");
        }
    }
}
