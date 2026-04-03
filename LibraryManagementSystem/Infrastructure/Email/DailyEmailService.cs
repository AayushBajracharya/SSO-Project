using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Domain.Entities.Modles;           
using Infrastructure.Data;             

namespace Infrastructure.Email
{
    public class DailyEmailService : IHostedService, IDisposable
    {
        private readonly IServiceScopeFactory _scopeFactory;   
        private readonly Email _emailService;
        private readonly ILogger<DailyEmailService> _logger;
        private Timer _timer;

        public DailyEmailService(
            IServiceScopeFactory scopeFactory,
            Email emailService,
            ILogger<DailyEmailService> logger)
        {
            _scopeFactory = scopeFactory;
            _emailService = emailService;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Daily Email Service is starting.");

            // First run after 2 hours, then every 2 hours (no instant send on app start)
            _timer = new Timer(SendEmails, null, TimeSpan.FromHours(2), TimeSpan.FromHours(2));

            return Task.CompletedTask;
        }

        private void SendEmails(object state) => _ = SendEmailsAsync();  

        private async Task SendEmailsAsync()
        {
            _logger.LogInformation("Starting to send emails...");

            try
            {
                // Create a new scope because DbContext is Scoped and HostedService is Singleton
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

                var overdueUsers = await GetOverdueBooksAsync(context);

                foreach (var user in overdueUsers)
                {
                    var subject = "Overdue Book Notification";
                    var body = $"Dear {user.Name},<br/>" +
                               $"The book titled '<b>{user.BookTitle}</b>' is overdue. Please return it as soon as possible.";

                    await _emailService.SendEmailAsync(user.Email, subject, body);
                }

                _logger.LogInformation($"Emails sent successfully to {overdueUsers.Count()} users.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while sending emails.");
            }
        }

        private async Task<IEnumerable<EmailData>> GetOverdueBooksAsync(LibraryDbContext context)
        {
            // Calls your existing stored procedure using EF Core (no Dapper needed)
            return await context.Database
                .SqlQueryRaw<EmailData>("EXEC usp_GetOverdueBooks")
                .ToListAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Daily Email Service is stopping.");
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose() => _timer?.Dispose();
    }
}