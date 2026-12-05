using System;
using Facet.Connect.Office365.Models;
using Facet.Connect.Office365.Services;
using Xunit;

namespace Facet.Connect.Office365.Tests;

public class Office365EmailServiceTests
{
    [Fact]
    public void Constructor_SetsConfigAndPath()
    {
        var config = new Office365Config
        {
            TenantId = "tenant-1",
            ClientId = "client-1"
        };

        var service = new Office365EmailService(config, @"C:\path\auth.bin");
        Assert.Same(config, service.Config);
        Assert.IsAssignableFrom<IEmailService>(service);
        Assert.IsAssignableFrom<IOffice365EmailService>(service);
    }

    [Fact]
    public void Constructor_WithAuthPathProvider_Works()
    {
        var config = new Office365Config
        {
            TenantId = "tenant-1",
            ClientId = "client-1"
        };

        bool providerCalled = false;
        string Provider()
        {
            providerCalled = true;
            return @"C:\dynamic\path.bin";
        }

        var service = new Office365EmailService(config, Provider);
        Assert.Same(config, service.Config);
    }

    [Fact]
    public void MicrosoftGraphEmailService_InheritsFromOffice365EmailService()
    {
        var config = new MicrosoftGraphConfig
        {
            TenantId = "tenant-1",
            ClientId = "client-1"
        };

        var service = new MicrosoftGraphEmailService(config, @"C:\path\auth.bin");
        Assert.IsAssignableFrom<Office365EmailService>(service);
        Assert.IsAssignableFrom<IEmailService>(service);
        Assert.IsAssignableFrom<IOffice365EmailService>(service);
    }
}
