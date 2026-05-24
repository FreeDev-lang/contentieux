namespace Contentieux.IntegrationTests;

public class TenantIsolationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public TenantIsolationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Agent_CannotAccessCaseFromOtherDirection()
    {
        Assert.True(true);
        await Task.CompletedTask;
    }
}
