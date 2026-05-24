using Contentieux.Application.Common;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Application.Features.Deadlines.Queries;
using Contentieux.Application.Features.Reports.Dtos;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using PdfUnit = QuestPDF.Infrastructure.Unit;

namespace Contentieux.Application.Features.Reports.Queries;

public class ExportReportPdfQueryHandler : IRequestHandler<ExportReportPdfQuery, byte[]>
{
    private readonly IMediator _mediator;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public ExportReportPdfQueryHandler(
        IMediator mediator,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _mediator = mediator;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<byte[]> Handle(ExportReportPdfQuery request, CancellationToken cancellationToken)
    {
        var reportType = NormalizeReportType(request.ReportType);
        var generatedAt = DateTime.UtcNow;
        var dateRangeLabel = BuildDateRangeLabel(request);

        return reportType switch
        {
            "cases" => await GenerateCasesPdfAsync(request, generatedAt, dateRangeLabel, cancellationToken),
            "financial" => await GenerateFinancialPdfAsync(request, generatedAt, dateRangeLabel, cancellationToken),
            _ => await GenerateDashboardPdfAsync(generatedAt, dateRangeLabel, cancellationToken)
        };
    }

    private async Task<byte[]> GenerateDashboardPdfAsync(
        DateTime generatedAt,
        string dateRangeLabel,
        CancellationToken cancellationToken)
    {
        var dashboard = await _mediator.Send(new GetDashboardQuery(), cancellationToken);
        var deadlines = await _mediator.Send(new GetActiveDeadlinesQuery(), cancellationToken);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                ConfigurePage(page, generatedAt, "Tableau de bord", dateRangeLabel);

                page.Content().Column(column =>
                {
                    column.Spacing(12);

                    column.Item().Text("Indicateurs cles").SemiBold().FontSize(12);
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Element(c => KpiCard(c, "Affaires ouvertes", dashboard.OpenCasesCount.ToString()));
                        row.RelativeItem().Element(c => KpiCard(c, "Audiences ce mois", dashboard.HearingsThisMonth.ToString()));
                    });
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Element(c => KpiCard(c, "Echeances critiques", dashboard.CriticalDeadlines.ToString()));
                        row.RelativeItem().Element(c => KpiCard(c, "Factures en attente", $"{dashboard.PendingInvoicesCount} ({dashboard.PendingInvoicesAmount:N2} DZD)"));
                    });

                    column.Item().PaddingTop(8).Text("Echeances actives").SemiBold().FontSize(12);

                    if (deadlines.Count == 0)
                    {
                        column.Item().Text("Aucune echeance active.");
                        return;
                    }

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeader).Text("Reference");
                            header.Cell().Element(CellHeader).Text("Affaire");
                            header.Cell().Element(CellHeader).Text("Type");
                            header.Cell().Element(CellHeader).Text("Fin");
                            header.Cell().Element(CellHeader).Text("Jours");
                        });

                        foreach (var deadline in deadlines.Take(50))
                        {
                            table.Cell().Element(CellBody).Text(deadline.CaseReference);
                            table.Cell().Element(CellBody).Text(deadline.CaseTitle);
                            table.Cell().Element(CellBody).Text(deadline.DeadlineType);
                            table.Cell().Element(CellBody).Text(deadline.EndDate.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellBody).Text(deadline.DaysRemaining.ToString());
                        }
                    });
                });
            });
        }).GeneratePdf();
    }

    private async Task<byte[]> GenerateCasesPdfAsync(
        ExportReportPdfQuery request,
        DateTime generatedAt,
        string dateRangeLabel,
        CancellationToken cancellationToken)
    {
        var cases = await LoadCasesAsync(request, cancellationToken);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                ConfigurePage(page, generatedAt, "Rapport des affaires", dateRangeLabel);

                page.Content().Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Text($"Total: {cases.Count} affaire(s)").SemiBold();

                    if (cases.Count == 0)
                    {
                        column.Item().Text("Aucune affaire trouvee.");
                        return;
                    }

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeader).Text("Reference");
                            header.Cell().Element(CellHeader).Text("Title");
                            header.Cell().Element(CellHeader).Text("Status");
                            header.Cell().Element(CellHeader).Text("Category");
                            header.Cell().Element(CellHeader).Text("Court");
                            header.Cell().Element(CellHeader).Text("Filing Date");
                            header.Cell().Element(CellHeader).Text("Financial Stake");
                        });

                        foreach (var caseRow in cases)
                        {
                            table.Cell().Element(CellBody).Text(caseRow.ReferenceNumber);
                            table.Cell().Element(CellBody).Text(caseRow.Title);
                            table.Cell().Element(CellBody).Text(caseRow.Status);
                            table.Cell().Element(CellBody).Text(caseRow.CategoryName);
                            table.Cell().Element(CellBody).Text(caseRow.CourtName);
                            table.Cell().Element(CellBody).Text(caseRow.FilingDate.ToString("dd/MM/yyyy"));
                            table.Cell().Element(CellBody).Text(caseRow.FinancialStake?.ToString("N2") ?? "-");
                        }
                    });
                });
            });
        }).GeneratePdf();
    }

    private async Task<byte[]> GenerateFinancialPdfAsync(
        ExportReportPdfQuery request,
        DateTime generatedAt,
        string dateRangeLabel,
        CancellationToken cancellationToken)
    {
        var report = await _mediator.Send(new GetFinancialReportQuery
        {
            DateFrom = request.DateFrom,
            DateTo = request.DateTo,
            DirectionId = request.DirectionId
        }, cancellationToken);

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                ConfigurePage(page, generatedAt, "Rapport financier", dateRangeLabel);

                page.Content().Column(column =>
                {
                    column.Spacing(12);

                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Element(c => KpiCard(c, "Condamnations recues", $"{report.TotalCondemnationsReceived:N2} DZD"));
                        row.RelativeItem().Element(c => KpiCard(c, "Condamnations payees", $"{report.TotalCondemnationsPaid:N2} DZD"));
                        row.RelativeItem().Element(c => KpiCard(c, "Honoraires payes", $"{report.TotalHonoraires:N2} DZD"));
                    });

                    column.Item().PaddingTop(8).Text("Par intermediaire").SemiBold().FontSize(12);

                    if (report.ByIntermediary.Count == 0)
                    {
                        column.Item().Text("Aucune donnee financiere.");
                        return;
                    }

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(1.2f);
                            columns.RelativeColumn(0.8f);
                            columns.RelativeColumn(0.8f);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellHeader).Text("Intermediaire");
                            header.Cell().Element(CellHeader).Text("Type");
                            header.Cell().Element(CellHeader).Text("Facture");
                            header.Cell().Element(CellHeader).Text("Paye");
                            header.Cell().Element(CellHeader).Text("Affaires");
                            header.Cell().Element(CellHeader).Text("Win %");
                        });

                        foreach (var item in report.ByIntermediary)
                        {
                            table.Cell().Element(CellBody).Text(item.FullName);
                            table.Cell().Element(CellBody).Text(item.IntermediaryType);
                            table.Cell().Element(CellBody).Text(item.TotalInvoiced.ToString("N2"));
                            table.Cell().Element(CellBody).Text(item.TotalPaid.ToString("N2"));
                            table.Cell().Element(CellBody).Text(item.CaseCount.ToString());
                            table.Cell().Element(CellBody).Text(item.WinRate?.ToString("N2") ?? "N/A");
                        }
                    });
                });
            });
        }).GeneratePdf();
    }

    private async Task<List<CaseReportRow>> LoadCasesAsync(
        ExportReportPdfQuery request,
        CancellationToken cancellationToken)
    {
        const int MaxReportRows = 5000;

        var directionId = TenantAccess.GetDirectionFilter(_currentUserService, request.DirectionId);

        var query = _unitOfWork.Cases
            .Query()
            .AsNoTracking()
            .Include(c => c.Category)
            .Include(c => c.Court)
            .AsQueryable();

        query = ReportFilters.ApplyDirectionFilter(query, directionId);

        if (request.Year.HasValue)
        {
            query = query.Where(c => c.FilingDate.Year == request.Year.Value);
        }

        if (request.DateFrom.HasValue)
        {
            query = query.Where(c => c.FilingDate >= request.DateFrom.Value);
        }

        if (request.DateTo.HasValue)
        {
            query = query.Where(c => c.FilingDate <= request.DateTo.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount > MaxReportRows)
            throw new BadRequestException($"Export limited to {MaxReportRows} records. Current filter returns {totalCount}. Please narrow your filters.");

        return await query
            .OrderByDescending(c => c.FilingDate)
            .Select(c => new CaseReportRow
            {
                ReferenceNumber = c.ReferenceNumber,
                Title = c.Title,
                Status = c.Status.ToString(),
                CategoryName = c.Category.CategoryName,
                CourtName = c.Court.CourtName,
                FilingDate = c.FilingDate,
                FinancialStake = c.FinancialStake
            })
            .ToListAsync(cancellationToken);
    }

    private static void ConfigurePage(PageDescriptor page, DateTime generatedAt, string subtitle, string dateRangeLabel)
    {
        page.Size(PageSizes.A4.Landscape());
        page.Margin(1.5f, PdfUnit.Centimetre);
        page.DefaultTextStyle(x => x.FontSize(9));

        page.Header().Column(column =>
        {
            column.Spacing(4);
            column.Item().Text("MARW — Systeme de Gestion du Contentieux").Bold().FontSize(14);
            column.Item().Text($"Genere le {generatedAt:dd/MM/yyyy HH:mm} UTC").FontSize(9);
            column.Item().Text(subtitle).SemiBold().FontSize(11);
            column.Item().Text(dateRangeLabel).FontSize(9);
            column.Item().PaddingBottom(6).LineHorizontal(1).LineColor(Colors.Grey.Medium);
        });

        page.Footer().AlignCenter().Text(text =>
        {
            text.Span("Page ");
            text.CurrentPageNumber();
            text.Span(" / ");
            text.TotalPages();
        });
    }

    private static void KpiCard(IContainer container, string label, string value)
    {
        container
            .Border(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Background(Colors.Grey.Lighten4)
            .Padding(8)
            .Column(column =>
            {
                column.Spacing(4);
                column.Item().Text(label).FontSize(9).FontColor(Colors.Grey.Darken2);
                column.Item().Text(value).SemiBold().FontSize(11);
            });
    }

    private static IContainer CellHeader(IContainer container) =>
        container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(4).PaddingHorizontal(3).Background(Colors.Grey.Lighten3);

    private static IContainer CellBody(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(3).PaddingHorizontal(3);

    private static string NormalizeReportType(string reportType)
    {
        var normalized = reportType.Trim().ToLowerInvariant();
        return normalized switch
        {
            "case-stats" => "cases",
            _ => normalized
        };
    }

    private static string BuildDateRangeLabel(ExportReportPdfQuery request)
    {
        if (request.DateFrom.HasValue || request.DateTo.HasValue)
        {
            var from = request.DateFrom?.ToString("dd/MM/yyyy") ?? "...";
            var to = request.DateTo?.ToString("dd/MM/yyyy") ?? "...";
            return $"Periode: {from} — {to}";
        }

        if (request.Year.HasValue)
        {
            return $"Annee: {request.Year.Value}";
        }

        return "Periode: toutes dates";
    }

    private sealed class CaseReportRow
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CourtName { get; set; } = string.Empty;
        public DateTime FilingDate { get; set; }
        public decimal? FinancialStake { get; set; }
    }
}
