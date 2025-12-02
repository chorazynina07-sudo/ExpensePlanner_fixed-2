using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace ExpensePlanner.Services
{
    public class BudgetAlertHostedService : IHostedService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public BudgetAlertHostedService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            // schedule background work; for simplicity invoke once here
            _ = RunChecksAsync();
            return Task.CompletedTask;
        }

        private async Task RunChecksAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<BudgetAlertService>();
            // Call the parameterless overload which exists in BudgetAlertService
            await service.CheckAndNotifyAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
