using FluentAssertions;
using System.Net.Http.Json;
using System.Text.Json;

namespace Contentieux.IntegrationTests;

public class BusinessRulesTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public BusinessRulesTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateCase_WithoutParties_Returns400()
    {
        await LoginAsAdmin();
        var response = await _client.PostAsJsonAsync("/api/v1/cases", new
        {
            ReferenceNumber = "TEST/2025/001",
            Title = "Test Case",
            CaseNature = "PremiereInstance",
            FilingDate = "2025-01-01",
            CategoryId = 1,
            CourtId = 1,
            OurRole = "Demandeur",
            Parties = Array.Empty<object>(),
            IntermediaryIds = Array.Empty<object>()
        });
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }

    private async Task LoginAsAdmin()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", new { Username = "admin", Password = "admnMARWpass" });
        loginResponse.EnsureSuccessStatusCode();
        var content = await loginResponse.Content.ReadFromJsonAsync<LoginTokenResponse>(new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", content!.AccessToken);
    }

    private sealed class LoginTokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
    }
}
