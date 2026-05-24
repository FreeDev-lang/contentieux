using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Intermediaries.Commands;

public class CreateIntermediaryCommandHandler : IRequestHandler<CreateIntermediaryCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public CreateIntermediaryCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateIntermediaryCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<IntermediaryType>(request.IntermediaryType, true, out var intermediaryType))
        {
            throw new BadRequestException("Invalid intermediary type.");
        }

        var licenseExists = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .AnyAsync(i => i.LicenseNumber == request.LicenseNumber, cancellationToken);

        if (licenseExists)
        {
            throw new BadRequestException("License number already exists.");
        }

        var now = DateTime.UtcNow;

        var intermediary = new Intermediary
        {
            IntermediaryType = intermediaryType,
            FullName = request.FullName,
            LicenseNumber = request.LicenseNumber,
            Speciality = request.Speciality,
            BarAssociation = request.BarAssociation,
            Address = request.Address,
            Phone = request.Phone,
            Email = request.Email,
            BankAccount = request.BankAccount,
            Notes = request.Notes,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        await _unitOfWork.Repository<Intermediary>().AddAsync(intermediary);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Create, "intermediary", intermediary.IntermediaryId, $"Created intermediary: {intermediary.FullName}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return intermediary.IntermediaryId;
    }
}
