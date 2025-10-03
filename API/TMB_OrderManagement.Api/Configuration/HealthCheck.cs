using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TMB_OrderManagement.Api.Configuration
{
    public static class HealthCheck
    {
        public static void ConfigureHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddNpgSql(
                    configuration["ConnectionStrings:DefaultConnection"],
                    healthQuery: "SELECT 1",
                    name: "PostgreSQL",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new[] { "Feedback", "Database" });

            services.AddHealthChecksUI(opt =>
            {
                opt.SetEvaluationTimeInSeconds(10);
                opt.MaximumHistoryEntriesPerEndpoint(60);
                opt.SetApiMaxActiveRequests(1);
                opt.AddHealthCheckEndpoint("feedback api", "/api/health");
            })
            .AddInMemoryStorage();
        }
    }
}
