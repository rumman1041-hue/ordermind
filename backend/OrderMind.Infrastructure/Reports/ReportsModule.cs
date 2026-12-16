using Microsoft.Extensions.DependencyInjection;
using OrderMind.Core.Interfaces;

namespace OrderMind.Infrastructure.Reports;

/// <summary>Rumman's module: dashboard reports. The ReportSettings binding is done in Program.cs.</summary>
public static class ReportsModule
{
    public static IServiceCollection AddReportsModule(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IReportService, ReportService>();

        // TODO after Orders/Products are merged: replace with EfReportDataSource (see integration/EfReportDataSource.cs.txt).
        services.AddScoped<IReportDataSource, EmptyReportDataSource>();
        return services;
    }
}
