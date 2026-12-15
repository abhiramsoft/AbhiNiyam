using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.MsSql;

namespace AbhiRam.ERP.Tests;

/// <summary>Runs the real app against a throwaway SQL Server container (needs Docker).</summary>
public sealed class ErpAppFixture : IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
    public WebApplicationFactory<Program> Factory { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _sql.StartAsync();
        var cs = _sql.GetConnectionString().Replace("Database=master", "Database=AbhiNiyamTests");
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => { b.UseEnvironment("Testing"); b.UseSetting("ConnectionStrings:Erp", cs); });
    }

    public async Task DisposeAsync() { await Factory.DisposeAsync(); await _sql.DisposeAsync(); }
}

public class WebAppTests(ErpAppFixture app) : IClassFixture<ErpAppFixture>
{
    private HttpClient Client() => app.Factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });

    private static async Task<string> Token(HttpClient c, string url) =>
        Regex.Match(await c.GetStringAsync(url), "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"").Groups[1].Value;

    [Fact]
    public async Task Setup_then_permissions_are_enforced()
    {
        var c = Client();
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/health")).StatusCode);
        var first = await c.GetAsync("/");
        Assert.Contains("/Setup", first.Headers.Location?.ToString());
        Assert.True(first.Headers.Contains("X-Content-Type-Options") || (await c.GetAsync("/Setup")).Headers.Contains("X-Content-Type-Options"));

        var token = await Token(c, "/Setup");
        var res = await c.PostAsync("/Setup", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token, ["LegalName"] = "Test Co Pvt Ltd", ["ShortName"] = "Test", ["City"] = "Hyderabad",
            ["FounderName"] = "Founder Test", ["Email"] = "f@example.com", ["Password"] = "Strong#Pass2027", ["Confirm"] = "Strong#Pass2027",
        }));
        Assert.Equal(HttpStatusCode.Redirect, res.StatusCode);

        // The founder can open finance; an anonymous visitor cannot.
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/Finance/TrialBalance")).StatusCode);
        var anon = await Client().GetAsync("/Finance/TrialBalance");
        Assert.Equal(HttpStatusCode.Redirect, anon.StatusCode);
        Assert.Contains("/Account/Login", anon.Headers.Location?.ToString());
    }
}
