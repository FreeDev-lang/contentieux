using Contentieux.Application.Common.Exceptions;
using Contentieux.Domain.Entities;
using Contentieux.Domain.Enums;
using Contentieux.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Contentieux.Application.Features.Contracts.Commands;

public class CreateContractCommandHandler : IRequestHandler<CreateContractCommand, int>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IAuditService _auditService;

    public CreateContractCommandHandler(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _auditService = auditService;
    }

    public async Task<int> Handle(CreateContractCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<ContractType>(request.ContractType, true, out var contractType))
        {
            throw new BadRequestException("Invalid contract type.");
        }

        if (!Enum.TryParse<FeeType>(request.FeeType, true, out var feeType))
        {
            throw new BadRequestException("Invalid fee type.");
        }

        var intermediary = await _unitOfWork.Repository<Intermediary>()
            .Query()
            .FirstOrDefaultAsync(i => i.IntermediaryId == request.IntermediaryId && i.IsActive, cancellationToken);

        if (intermediary is null)
        {
            throw new NotFoundException(nameof(Intermediary), request.IntermediaryId);
        }

        var contract = new Contract
        {
            IntermediaryId = request.IntermediaryId,
            ContractNumber = request.ContractNumber,
            ContractType = contractType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            FeeType = feeType,
            FeeAmount = request.FeeAmount,
            Description = request.Description,
            IsActive = true,
            CreatedBy = _currentUserService.UserId,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Repository<Contract>().AddAsync(contract);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(AuditAction.Create, "contract", contract.ContractId, $"Created contract: {contract.ContractNumber}");
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return contract.ContractId;
    }
}
