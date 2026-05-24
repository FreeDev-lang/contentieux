namespace Contentieux.Application.Features.Cases.Queries;

public interface ICaseFilterParameters
{
    string? Status { get; }
    int? CategoryId { get; }
    int? CourtId { get; }
    int? Year { get; }
    string? Search { get; }
    int? IntermediaryId { get; }
    int? DirectionId { get; }
}
