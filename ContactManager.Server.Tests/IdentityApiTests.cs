using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ContactManager.Server.Contexts;
using ContactManager.Server.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ContactManager.Server.Tests;

public class IdentityApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string Password = "Passw0rd!";

    private readonly CustomWebApplicationFactory _factory;

    public IdentityApiTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        EnsureDatabaseCreated();
    }

    [Fact]
    public async Task Register_WithoutToken_Succeeds()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/register", new
        {
            email = NewEmail("register"),
            password = Password,
            name = "Reg",
            surname = "User",
            phoneNumber = "1234567890",
            category = "Private",
            subCategory = "Client",
            otherSubCategory = (string?)null,
            birthDate = "1990-01-01",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_WithoutToken_ReturnsUnauthorized()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsync("/getall", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_WithToken_ReturnsOk()
    {
        var email = NewEmail("getall");
        await SeedUserAsync(email, Password);
        var token = await LoginAsync(email, Password);

        var client = CreateAuthenticatedClient(token);
        var response = await client.PostAsync("/getall", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_AnotherUsersId_AsAuthenticatedUser_ReturnsOk()
    {
        var target = await SeedUserAsync(NewEmail("target"), Password);
        var viewer = await SeedUserAsync(NewEmail("viewer"), Password);
        var token = await LoginAsync(viewer.Email!, Password);

        var client = CreateAuthenticatedClient(token);
        var response = await client.PostAsJsonAsync("/getById", new { id = target.Id });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFoundProblemDetails()
    {
        var viewer = await SeedUserAsync(NewEmail("viewer"), Password);
        var token = await LoginAsync(viewer.Email!, Password);

        var client = CreateAuthenticatedClient(token);
        var response = await client.PostAsJsonAsync(
            "/getById",
            new { id = Guid.NewGuid().ToString() });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Update_AnotherUsersId_ReturnsForbidden()
    {
        var victim = await SeedUserAsync(NewEmail("victim"), Password);
        var attacker = await SeedUserAsync(NewEmail("attacker"), Password);
        var token = await LoginAsync(attacker.Email!, Password);

        var client = CreateAuthenticatedClient(token);
        var response = await client.PostAsJsonAsync("/update", new
        {
            id = victim.Id,
            email = victim.Email,
            name = "Hacked",
            surname = "User",
            phoneNumber = "1111111111",
            category = "Business",
            subCategory = "Boss",
            otherSubCategory = (string?)null,
            birthDate = "1990-01-01",
        });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AnotherUsersId_ReturnsForbidden()
    {
        var victim = await SeedUserAsync(NewEmail("victim"), Password);
        var attacker = await SeedUserAsync(NewEmail("attacker"), Password);
        var token = await LoginAsync(attacker.Email!, Password);

        var client = CreateAuthenticatedClient(token);
        var response = await client.PostAsJsonAsync("/delete", new { id = victim.Id });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Update_OwnId_Succeeds()
    {
        var user = await SeedUserAsync(NewEmail("own"), Password);
        var token = await LoginAsync(user.Email!, Password);

        var client = CreateAuthenticatedClient(token);
        var response = await client.PostAsJsonAsync("/update", new
        {
            id = user.Id,
            email = user.Email,
            name = "Updated",
            surname = "User",
            phoneNumber = "9999999999",
            category = "Private",
            subCategory = "Client",
            otherSubCategory = (string?)null,
            birthDate = "1991-02-02",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Update_AnotherUsersId_AsAdmin_Succeeds()
    {
        var victim = await SeedUserAsync(NewEmail("victim"), Password);
        var admin = await SeedUserAsync(NewEmail("admin"), Password, isAdmin: true);
        var token = await LoginAsync(admin.Email!, Password);

        var client = CreateAuthenticatedClient(token);
        var response = await client.PostAsJsonAsync("/update", new
        {
            id = victim.Id,
            email = victim.Email,
            name = "AdminUpdated",
            surname = "User",
            phoneNumber = "1111111111",
            category = "Business",
            subCategory = "Boss",
            otherSubCategory = (string?)null,
            birthDate = "1990-01-01",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private void EnsureDatabaseCreated()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
        db.Database.EnsureCreated();
    }

    private static string NewEmail(string prefix) => $"{prefix}-{Guid.NewGuid():N}@test.com";

    private async Task<Contact> SeedUserAsync(string email, string password, bool isAdmin = false)
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Contact>>();

        var user = new Contact
        {
            UserName = email,
            Email = email,
            Name = "First",
            Surname = "Last",
            PhoneNumber = "1234567890",
            Category = Category.Private,
            BirthDate = new DateTime(1990, 1, 1),
        };

        var result = await userManager.CreateAsync(user, password);
        Assert.True(result.Succeeded, string.Join(", ", result.Errors.Select(e => e.Description)));

        if (isAdmin)
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                var createResult = await roleManager.CreateAsync(new IdentityRole("Admin"));
                Assert.True(createResult.Succeeded, string.Join(", ", createResult.Errors.Select(e => e.Description)));
            }

            var addResult = await userManager.AddToRoleAsync(user, "Admin");
            Assert.True(addResult.Succeeded, string.Join(", ", addResult.Errors.Select(e => e.Description)));
        }

        return user;
    }

    private async Task<string> LoginAsync(string email, string password)
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/login", new { email, password });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(body);
        var token = document.RootElement.GetProperty("accessToken").GetString();

        Assert.False(string.IsNullOrEmpty(token), "Login did not return an access token.");

        return token!;
    }

    private HttpClient CreateAuthenticatedClient(string token)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
