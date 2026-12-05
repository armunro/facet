using Facet.Connect.Office365.Models;
using Xunit;

namespace Facet.Connect.Office365.Tests;

public class Office365ConfigTests
{
    [Fact]
    public void IsConfigured_ReturnsFalse_WhenEmpty()
    {
        var config = new Office365Config();
        Assert.False(config.IsConfigured);
    }

    [Theory]
    [InlineData("", "client-id")]
    [InlineData("   ", "client-id")]
    [InlineData("tenant-id", "")]
    [InlineData("tenant-id", "   ")]
    [InlineData(null, "client-id")]
    [InlineData("tenant-id", null)]
    public void IsConfigured_ReturnsFalse_WhenEitherFieldIsMissing(string? tenantId, string? clientId)
    {
        var config = new Office365Config
        {
            TenantId = tenantId!,
            ClientId = clientId!
        };
        Assert.False(config.IsConfigured);
    }

    [Fact]
    public void IsConfigured_ReturnsTrue_WhenBothTenantAndClientProvided()
    {
        var config = new Office365Config
        {
            TenantId = "00000000-0000-0000-0000-000000000000",
            ClientId = "11111111-1111-1111-1111-111111111111",
            ClientSecret = "secret-value",
            AuthRecordPath = @"C:\data\auth.bin"
        };
        Assert.True(config.IsConfigured);
        Assert.Equal("secret-value", config.ClientSecret);
        Assert.Equal(@"C:\data\auth.bin", config.AuthRecordPath);
    }

    [Fact]
    public void MicrosoftGraphConfig_DerivesFromOffice365Config()
    {
        var graphConfig = new MicrosoftGraphConfig
        {
            TenantId = "tenant",
            ClientId = "client"
        };
        Assert.IsAssignableFrom<Office365Config>(graphConfig);
        Assert.True(graphConfig.IsConfigured);
    }
}
