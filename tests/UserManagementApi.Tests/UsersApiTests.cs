using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using UserManagementApi.Models;

namespace UserManagementApi.Tests;

public class UsersApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ValidToken = "dev-secret-token-custom";
    private readonly WebApplicationFactory<Program> _factory;

    public UsersApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private HttpClient CreateAuthenticatedClient()
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ValidToken);
        return client;
    }

    [Fact]
    public async Task HealthEndpoint_DoesNotRequireAuthentication()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetUsers_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/users");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetUsers_WithValidToken_ReturnsSeededUsers()
    {
        var client = CreateAuthenticatedClient();
        var response = await client.GetAsync("/api/users");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var users = await response.Content.ReadFromJsonAsync<List<User>>();
        Assert.NotNull(users);
        Assert.True(users.Count >= 3);
    }

    [Fact]
    public async Task GetUserById_NotFound_Returns404()
    {
        var client = CreateAuthenticatedClient();
        var response = await client.GetAsync("/api/users/99999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateUser_InvalidPayload_Returns400()
    {
        var client = CreateAuthenticatedClient();
        var invalid = new User
        {
            FirstName = "A",
            LastName = "",
            Email = "not-an-email",
            Role = ""
        };

        var response = await client.PostAsJsonAsync("/api/users", invalid);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateUser_DuplicateEmail_Returns409()
    {
        var client = CreateAuthenticatedClient();
        var duplicate = new User
        {
            FirstName = "Alice",
            LastName = "Clone",
            Email = "alice@techhive.local",
            Role = "User"
        };

        var response = await client.PostAsJsonAsync("/api/users", duplicate);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CrudLifecycle_CreateUpdateAndDelete_Succeeds()
    {
        var client = CreateAuthenticatedClient();
        var uniqueEmail = $"diego.{Guid.NewGuid():N}@techhive.local";

        var createResponse = await client.PostAsJsonAsync("/api/users", new User
        {
            FirstName = "Diego",
            LastName = "Costa",
            Email = uniqueEmail,
            Role = "Developer",
            IsActive = true
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(created);

        var updateResponse = await client.PutAsJsonAsync($"/api/users/{created.Id}", new User
        {
            FirstName = "Diego",
            LastName = "Costa",
            Email = uniqueEmail,
            Role = "Tech Lead",
            IsActive = true
        });

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<User>();
        Assert.NotNull(updated);
        Assert.Equal("Tech Lead", updated.Role);

        var deleteResponse = await client.DeleteAsync($"/api/users/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDelete = await client.GetAsync($"/api/users/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);
    }
}
