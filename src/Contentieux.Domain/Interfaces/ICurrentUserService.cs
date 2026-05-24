namespace Contentieux.Domain.Interfaces;

public interface ICurrentUserService
{
    int UserId { get; }
    int DirectionId { get; }
    string Role { get; }
    bool IsCentralDirection { get; }
}
