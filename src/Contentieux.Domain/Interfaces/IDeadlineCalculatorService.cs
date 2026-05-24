namespace Contentieux.Domain.Interfaces;

public interface IDeadlineCalculatorService
{
    Task CalculateAndCreateDeadlinesAsync(int judgmentId, DateTime notificationDate);
}
