using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Net.Mail;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;

namespace XPertWebApp.Utility;

public class NotificationService
{
    private readonly MySqlServerDbContext _context;

    public NotificationService(MySqlServerDbContext context)
    {
        _context = context;
    }

    public async Task SendToAdminAsync(string title, string description, string link)
    {
        try
        {
            var adminUsers = await _context.Users
                                    .Where(u => u.Active == true && u.IsApproved == true && u.SubscribeWeb == true && (u.RoleId == (int)Constant.Role.Admin || u.RoleId == (int)Constant.Role.SuperAdmin))
                                    .ToListAsync();

            if (adminUsers != null)
            {
                foreach (var u in adminUsers)
                {
                    var notification = new Notification
                    {
                        UserId = u.Id,
                        Title = title,
                        Description = description,
                        Link = link,
                        AssignedDate = DateTime.Now,
                        IsRead = false,
                        Active = true,
                        CreatedBy = 1, //system user 
                        CreatedDate = DateTime.Now,
                        RowGuid = Guid.NewGuid(),
                    };

                    _context.Add(notification);
                    await _context.SaveChangesAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    public async Task SendToSuperAdminAsync(string title, string description, string link)
    {
        try
        {
            var adminUsers = await _context.Users
                                    .Where(u => u.Active == true && u.IsApproved == true && u.SubscribeWeb == true && u.RoleId == (int)Constant.Role.SuperAdmin)
                                    .ToListAsync();

            if (adminUsers != null)
            {
                foreach (var u in adminUsers)
                {
                    var notification = new Notification
                    {
                        UserId = u.Id,
                        Title = title,
                        Description = description,
                        Link = link,
                        AssignedDate = DateTime.Now,
                        IsRead = false,
                        Active = true,
                        CreatedBy = 1, //system user 
                        CreatedDate = DateTime.Now,
                        RowGuid = Guid.NewGuid(),
                    };

                    _context.Add(notification);
                    await _context.SaveChangesAsync();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    public async Task SendToTeacherAsync(int teacherId, string title, string description, string link)
    {
        try
        {
            var teacher = await _context.Users
                                    .Where(u => u.Active == true && u.IsApproved == true && u.SubscribeWeb == true && (u.RoleId == (int)Constant.Role.Teacher)).FirstOrDefaultAsync();

            if (teacher != null)
            {
                var notification = new Notification
                {
                    UserId = teacherId,
                    Title = title,
                    Description = description,
                    Link = link,
                    AssignedDate = DateTime.Now,
                    IsRead = false,
                    Active = true,
                    CreatedBy = 1, //system user 
                    CreatedDate = DateTime.Now,
                    RowGuid = Guid.NewGuid(),
                };

                _context.Add(notification);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
