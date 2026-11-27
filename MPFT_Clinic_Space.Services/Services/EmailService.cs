using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace MPFT_Clinic_Space.Services.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly EmailSettings _emailSettings;
        public EmailService(IOptions<EmailSettings> settings,ILogger<EmailService> logger)
        {
            _emailSettings = settings.Value;
            _logger = logger;
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            Directory.CreateDirectory(_emailSettings.OutputDirectory);

            var fileName = $"{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.eml";
            var path = Path.Combine(_emailSettings.OutputDirectory, fileName);

            var content =
                $"From: {_emailSettings.FromAddress}\r\n" +
                $"To: {to}\r\n" +
                $"Subject: {subject}\r\n" +
                $"Date: {DateTime.UtcNow:R}\r\n" +
                "Content-Type: text/plain; charset=utf-8\r\n" +
                "\r\n" +
                body;

            await File.WriteAllTextAsync(path, content);
            _logger.LogInformation("Email to {To} written to {Path}", to, path);
        }
    }
}
