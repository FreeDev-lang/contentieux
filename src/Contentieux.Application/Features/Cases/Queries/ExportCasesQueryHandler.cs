using ClosedXML.Excel;
using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Cases.Queries;

public class ExportCasesQueryHandler : IRequestHandler<ExportCasesQuery, byte[]>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public ExportCasesQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<byte[]> Handle(ExportCasesQuery request, CancellationToken cancellationToken)
    {
        const int MaxExportRows = 10000;

        var query = _unitOfWork.Cases.Query()
            .Include(c => c.Category)
            .Include(c => c.Court)
            .Include(c => c.Direction)
            .Include(c => c.CaseParties)
                .ThenInclude(cp => cp.Party)
            .Include(c => c.CaseIntermediaries)
            .AsQueryable();

        query = CaseQueryBuilder.ApplyFilters(query, request, _currentUserService);

        var totalCount = await query.CountAsync(cancellationToken);
        if (totalCount > MaxExportRows)
            throw new BadRequestException($"Export limited to {MaxExportRows} records. Current filter returns {totalCount}. Please narrow your filters.");

        var cases = await CaseQueryBuilder.ProjectToListDto(query)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Cases");

        worksheet.Cell(1, 1).Value = "CaseId";
        worksheet.Cell(1, 2).Value = "ReferenceNumber";
        worksheet.Cell(1, 3).Value = "Title";
        worksheet.Cell(1, 4).Value = "Status";
        worksheet.Cell(1, 5).Value = "CaseNature";
        worksheet.Cell(1, 6).Value = "FilingDate";
        worksheet.Cell(1, 7).Value = "CategoryName";
        worksheet.Cell(1, 8).Value = "CourtName";
        worksheet.Cell(1, 9).Value = "OurRole";
        worksheet.Cell(1, 10).Value = "DirectionName";
        worksheet.Cell(1, 11).Value = "FinancialStake";
        worksheet.Cell(1, 12).Value = "CreatedAt";

        for (var i = 0; i < cases.Count; i++)
        {
            var row = i + 2;
            var caseItem = cases[i];

            worksheet.Cell(row, 1).Value = caseItem.CaseId;
            worksheet.Cell(row, 2).Value = caseItem.ReferenceNumber;
            worksheet.Cell(row, 3).Value = caseItem.Title;
            worksheet.Cell(row, 4).Value = caseItem.Status;
            worksheet.Cell(row, 5).Value = caseItem.CaseNature;
            worksheet.Cell(row, 6).Value = caseItem.FilingDate;
            worksheet.Cell(row, 7).Value = caseItem.CategoryName;
            worksheet.Cell(row, 8).Value = caseItem.CourtName;
            worksheet.Cell(row, 9).Value = caseItem.OurRole;
            worksheet.Cell(row, 10).Value = caseItem.DirectionName;
            worksheet.Cell(row, 11).Value = caseItem.FinancialStake;
            worksheet.Cell(row, 12).Value = caseItem.CreatedAt;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
