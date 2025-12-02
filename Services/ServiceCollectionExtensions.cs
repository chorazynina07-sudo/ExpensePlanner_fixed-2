using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpensePlanner.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddExpensePlannerEmail(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

            var provider = configuration.GetValue<string>("EmailSettings:Provider") ?? "Smtp";

            if (provider.Equals("SendGrid", System.StringComparison.OrdinalIgnoreCase))
            {
                services.AddTransient<IEmailSender, SendGridEmailSender>();
            }
            else
            {
                services.AddTransient<IEmailSender, SmtpEmailSender>();
            }

            return services;
        }
    }
}
