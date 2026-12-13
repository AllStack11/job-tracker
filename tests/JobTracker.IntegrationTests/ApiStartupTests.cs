using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace JobTracker.IntegrationTests;

public sealed class ApiStartupTests
{
    [Fact]
    [Trait("Suite", "Fast")]
    public async Task ShippedApi_UnmappedPath_ReturnsNotFound()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
        });

        using var response = await client.GetAsync(
            "/jt008-unmapped", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
