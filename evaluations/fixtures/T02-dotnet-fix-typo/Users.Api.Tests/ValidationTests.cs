using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Users.Api.Tests;

public sealed class ValidationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Valid_registration_returns_created()
    {
        var response = await _client.PostAsJsonAsync(
            "/users",
            new RegisterUserRequest("ada@example.com", "Ada", 36),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Missing_email_is_rejected()
    {
        var errors = await PostInvalidAsync(new RegisterUserRequest(null, "Ada", 36));

        Assert.Equal(["Email is required"], errors["email"]);
    }

    [Fact]
    public async Task Malformed_email_is_rejected_with_message()
    {
        var errors = await PostInvalidAsync(new RegisterUserRequest("not-an-email", "Ada", 36));

        Assert.Equal(["Inavlid email address"], errors["email"]);
    }

    [Fact]
    public async Task Short_display_name_is_rejected()
    {
        var errors = await PostInvalidAsync(new RegisterUserRequest("bob@example.com", "B", 30));

        Assert.Equal(["Display name is too short"], errors["displayName"]);
    }

    [Fact]
    public async Task Underage_user_is_rejected()
    {
        var errors = await PostInvalidAsync(new RegisterUserRequest("kid@example.com", "Kid", 12));

        Assert.Equal(["You must be at least 13 years old"], errors["age"]);
    }

    [Fact]
    public async Task Duplicate_email_returns_conflict()
    {
        var request = new RegisterUserRequest("grace@example.com", "Grace", 45);
        await _client.PostAsJsonAsync("/users", request, TestContext.Current.CancellationToken);

        var response = await _client.PostAsJsonAsync(
            "/users",
            request with { Email = "GRACE@example.com" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private async Task<IDictionary<string, string[]>> PostInvalidAsync(RegisterUserRequest request)
    {
        var response = await _client.PostAsJsonAsync("/users", request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(problem);
        return problem.Errors;
    }
}
