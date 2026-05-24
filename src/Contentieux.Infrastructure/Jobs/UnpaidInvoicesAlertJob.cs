using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using Contentieux.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Infrastructure.Jobs;

public class UnpaidInvoicesAlertJob
{
    private readonly ContentieuxDbContext _context;
    private readonly INotificationService _notificationService;

    public UnpaidInvoicesAlertJob(ContentieuxDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task ExecuteAsync()
    {
        var cutoff = DateTime.UtcNow.AddDays(-30);

        var overdueInvoices = await _context.Invoices
            .Include(i => i.Case)
            .Where(i => i.Status == InvoiceStatus.Validee && i.ValidatedAt != null && i.ValidatedAt < cutoff)
            .ToListAsync();

        foreach (var invoice in overdueInvoices)
        {
            await _notificationService.NotifyRoleAsync(
                "responsable",
                invoice.Case.DirectionId,
                invoice.CaseId,
                NotificationType.InvoiceOverdue,
                "Facture impayee",
                $"La facture {invoice.InvoiceNumber} ({invoice.AmountTtc:N2} DZD) est validee depuis plus de 30 jours.",
                NotificationSeverity.Warning,
                $"/invoices/{invoice.InvoiceId}");
        }
    }
}
