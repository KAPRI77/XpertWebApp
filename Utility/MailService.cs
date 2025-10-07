using Microsoft.AspNetCore.Hosting;

using System.Net;
using System.Net.Mail;
using System.Text;
using XPertWebApp.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace XPertWebApp.Utility;

public class MailService
{
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _hostingEnvironment;

    public MailService(IConfiguration configuration, IWebHostEnvironment hostingEnvironment)
    {
        _configuration = configuration;
        _hostingEnvironment = hostingEnvironment;
    }

    public async Task SendReminderEmailAsync(AssignedCourseList data)
    {
        try
        {
            var smtpConfig = _configuration.GetSection("Notification").Get<NotificationConfiguration>();

            if (smtpConfig != null)
            {
                if (smtpConfig.SendMail)
                {
                    // Create a new SMTP client
                    using (SmtpClient smtpClient = new SmtpClient(smtpConfig.SMTP.Host, smtpConfig.SMTP.Port))
                    {
                        // Specify the credentials for the sender
                        smtpClient.Credentials = new NetworkCredential(smtpConfig.SMTP.FromEmailId, smtpConfig.SMTP.Pass);
                        //smtpClient.EnableSsl = true; // Enable SSL/TLS encryption

                        // Construct the full path to the HTML template file
                        //string templatePath = (@"wwwroot\email\template.html");
                        string templatePath = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", "email", "sendreminder.html");

                        // Load the HTML content from the email template file
                        string htmlBody = File.ReadAllText(templatePath);

                        var body = new StringBuilder(htmlBody);
                        body.Replace("{user}",data.FirstName);
                        body.Replace("{daycount}", data.ActiveDays.ToString());
                        body.Replace("{dept}", data.DepartmentName);
                        body.Replace("{sub}", data.SubjectName);
                        body.Replace("{cid}", data.CourseCode);
                        body.Replace("{cname}", data.CourseName);
                        body.Replace("{date}", data.AssignedOn?.ToString("MM/dd/yyyy"));
                        body.Replace("{link}", smtpConfig.SiteUrl);

                        // Create a new email message
                        var mailMessage = new MailMessage
                        {
                            From = new MailAddress(smtpConfig.SMTP.FromEmailId),
                            Subject = "Xpert - Course pending",
                            Body = body.ToString(),
                            IsBodyHtml = true,
                        };

                        mailMessage.To.Add(data.UserEmail!);
                        mailMessage.CC.Add(smtpConfig.SMTP.CCEmailId);

                        await smtpClient.SendMailAsync(mailMessage);
                        Console.WriteLine("Email sent successfully.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid smtp configuration.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    public async Task UserRegistrationEmailAsync(User data)
    {
        try
        {
            var smtpConfig = _configuration.GetSection("Notification").Get<NotificationConfiguration>();

            if (smtpConfig != null)
            {
                if (smtpConfig.SendMail)
                {
                    // Create a new SMTP client
                    using (SmtpClient smtpClient = new SmtpClient(smtpConfig.SMTP.Host, smtpConfig.SMTP.Port))
                    {
                        // Specify the credentials for the sender
                        smtpClient.Credentials = new NetworkCredential(smtpConfig.SMTP.FromEmailId, smtpConfig.SMTP.Pass);
                        //smtpClient.EnableSsl = true; // Enable SSL/TLS encryption

                        // Construct the full path to the HTML template file
                        //string templatePath = (@"wwwroot\email\template.html");
                        string templatePath = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", "email", "userregistration.html");

                        // Load the HTML content from the email template file
                        string htmlBody = File.ReadAllText(templatePath);

                        var body = new StringBuilder(htmlBody);
                        body.Replace("{user}", data.FirstName);
                        body.Replace("{email}", data.Email);
                        string roleName = Enum.GetName(typeof(Constant.Role), data.RoleId!)!;
                        body.Replace("{role}", roleName ?? "Unknown");
                        body.Replace("{pass}", data.PassKey);
                        body.Replace("{link}", smtpConfig.SiteUrl);

                        // Create a new email message
                        var mailMessage = new MailMessage
                        {
                            From = new MailAddress(smtpConfig.SMTP.FromEmailId),
                            Subject = "Xpert - User registration",
                            Body = body.ToString(),
                            IsBodyHtml = true,
                        };

                        mailMessage.To.Add(data.Email!);
                        mailMessage.CC.Add(smtpConfig.SMTP.CCEmailId);

                        await smtpClient.SendMailAsync(mailMessage);
                        Console.WriteLine("Email sent successfully.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid smtp configuration.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    public async Task SendExamReminderEmailAsync(SetExam data, User user)
    {
        try
        {
            var smtpConfig = _configuration.GetSection("Notification").Get<NotificationConfiguration>();

            if (smtpConfig != null)
            {
                if (smtpConfig.SendMail)
                {
                    // Create a new SMTP client
                    using (SmtpClient smtpClient = new SmtpClient(smtpConfig.SMTP.Host, smtpConfig.SMTP.Port))
                    {
                        // Specify the credentials for the sender
                        smtpClient.Credentials = new NetworkCredential(smtpConfig.SMTP.FromEmailId, smtpConfig.SMTP.Pass);
                        //smtpClient.EnableSsl = true; // Enable SSL/TLS encryption

                        // Construct the full path to the HTML template file
                        //string templatePath = (@"wwwroot\email\template.html");
                        string templatePath = Path.Combine(_hostingEnvironment.ContentRootPath, "wwwroot", "email", "examsendreminder.html");

                        // Load the HTML content from the email template file
                        string htmlBody = File.ReadAllText(templatePath);

                        var body = new StringBuilder(htmlBody);
                        body.Replace("{user}", user.FirstName);
                        body.Replace("{examname}", data.ExamName.ToString());
                        body.Replace("{link}", smtpConfig.SiteUrl);

                        // Create a new email message
                        var mailMessage = new MailMessage
                        {
                            From = new MailAddress(smtpConfig.SMTP.FromEmailId),
                            Subject = "Xpert - Exam pending",
                            Body = body.ToString(),
                            IsBodyHtml = true,
                        };

                        mailMessage.To.Add(user.Email!);
                        mailMessage.CC.Add(smtpConfig.SMTP.CCEmailId);

                        await smtpClient.SendMailAsync(mailMessage);
                        Console.WriteLine("Email sent successfully.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid smtp configuration.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
