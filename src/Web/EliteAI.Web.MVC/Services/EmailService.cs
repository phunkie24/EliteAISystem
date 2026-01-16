using EliteAI.Web.MVC.Models;

namespace EliteAI.Web.MVC.Services;

public interface IEmailService
{
    Task SendContactFormAsync(ContactFormModel model);
    Task SendWelcomeEmailAsync(string email, string name);
    Task SendPasswordResetEmailAsync(string email, string resetLink);
    Task SendCourseEnrollmentConfirmationAsync(string email, string courseName);
    Task SendCertificateEmailAsync(string email, string courseName, string certificateUrl);
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _configuration;

    public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task SendContactFormAsync(ContactFormModel model)
    {
        _logger.LogInformation("Sending contact form email from {Email}", model.Email);
        
        // In production, integrate with SendGrid, AWS SES, or SMTP
        // For now, just log
        await Task.CompletedTask;
        
        _logger.LogInformation("Contact form email sent successfully");
    }

    public async Task SendWelcomeEmailAsync(string email, string name)
    {
        _logger.LogInformation("Sending welcome email to {Email}", email);
        
        // Email template
        var subject = "Welcome to Elite AI Systems!";
        var body = $@"
            <h1>Welcome, {name}!</h1>
            <p>Thank you for joining Elite AI Systems.</p>
            <p>Start your journey to mastering AI engineering today!</p>
            <a href='https://eliteaisystems.com/courses'>Browse Courses</a>
        ";
        
        await SendEmailAsync(email, subject, body);
    }

    public async Task SendPasswordResetEmailAsync(string email, string resetLink)
    {
        _logger.LogInformation("Sending password reset email to {Email}", email);
        
        var subject = "Reset Your Password - Elite AI Systems";
        var body = $@"
            <h1>Password Reset Request</h1>
            <p>Click the link below to reset your password:</p>
            <a href='{resetLink}'>Reset Password</a>
            <p>This link will expire in 24 hours.</p>
            <p>If you didn't request this, please ignore this email.</p>
        ";
        
        await SendEmailAsync(email, subject, body);
    }

    public async Task SendCourseEnrollmentConfirmationAsync(string email, string courseName)
    {
        _logger.LogInformation("Sending enrollment confirmation to {Email} for course {Course}", email, courseName);
        
        var subject = $"Enrollment Confirmed: {courseName}";
        var body = $@"
            <h1>Enrollment Confirmed!</h1>
            <p>You've successfully enrolled in: <strong>{courseName}</strong></p>
            <p>Start learning now!</p>
            <a href='https://eliteaisystems.com/dashboard'>Go to Dashboard</a>
        ";
        
        await SendEmailAsync(email, subject, body);
    }

    public async Task SendCertificateEmailAsync(string email, string courseName, string certificateUrl)
    {
        _logger.LogInformation("Sending certificate email to {Email}", email);
        
        var subject = $"Congratulations! You've completed {courseName}";
        var body = $@"
            <h1>🎉 Congratulations!</h1>
            <p>You've successfully completed: <strong>{courseName}</strong></p>
            <p>Your certificate is ready:</p>
            <a href='{certificateUrl}'>Download Certificate</a>
        ";
        
        await SendEmailAsync(email, subject, body);
    }

    private async Task SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            // In production, use SendGrid, AWS SES, or SMTP
            // Example with SendGrid:
            /*
            var apiKey = _configuration["SendGrid:ApiKey"];
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress("noreply@eliteaisystems.com", "Elite AI Systems");
            var toAddress = new EmailAddress(to);
            var msg = MailHelper.CreateSingleEmail(from, toAddress, subject, body, body);
            await client.SendEmailAsync(msg);
            */
            
            _logger.LogInformation("Email sent to {To} with subject {Subject}", to, subject);
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {To}", to);
            throw;
        }
    }
}
