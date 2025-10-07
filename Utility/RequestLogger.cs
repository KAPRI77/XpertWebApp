using Microsoft.Net.Http.Headers;
using NuGet.Protocol.Core.Types;
using System.Net;
using XPertWebApp.DataAccess;
using XPertWebApp.Models;

namespace XPertWebApp;

public class RequestLogger
{    
    private readonly MySqlServerDbContext _context;

    public RequestLogger(MySqlServerDbContext context)
    {
        _context = context;
    }

    // Method for manual invocation
    public async Task LogRequestAsync(HttpContext context, int userId, string action)
    {
        // Log the request details
        var request = context.Request;
        var host = request.Host;
        var path = request.Path;
        var queryString = request.QueryString;
        var ipAddress = GetClientIpAddress(context);
        var userAgent = GetUserAgent(context);

        var logEntry = new ActivityLog
        {
            UserId = userId,
            Action = action,
            Host = host.ToString(),
            Path = path,
            QueryString = queryString.ToString(),
            IPAddress = ipAddress,
            UserAgent = userAgent,
            Active = true,
            RowGuid = Guid.NewGuid(),
            CreatedDate = DateTime.Now,
            CreatedBy = userId
        };

        // Save the log entry to the database
        _context.ActivityLogs.Add(logEntry);
        await _context.SaveChangesAsync();
    }

    private static string GetUserAgent(HttpContext context)
    {
        if (context.Request.Headers.TryGetValue(HeaderNames.UserAgent, out var userAgent))
        {
            return userAgent.ToString();
        }

        return "Not found";
    }

    private string GetClientIpAddress(HttpContext context)
    {
        // Check if the request came through a proxy or load balancer
        string ipAddress = context.Connection.RemoteIpAddress?.ToString();
        if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
        {
            ipAddress = context.Request.Headers["X-Forwarded-For"];
        }
        else if (context.Request.Headers.ContainsKey("X-Real-IP"))
        {
            ipAddress = context.Request.Headers["X-Real-IP"];
        }
        return ipAddress;
    }
}