using System;
using Facet.Connect.Office365.Models;
using Microsoft.Graph;

namespace Facet.Connect.Office365.Services;

public class MicrosoftGraphEmailService : Office365EmailService
{
    public MicrosoftGraphEmailService(Office365Config config, string? authRecordPath = null)
        : base(config, authRecordPath)
    {
    }

    public MicrosoftGraphEmailService(Office365Config config, Func<string> authRecordPathProvider)
        : base(config, authRecordPathProvider)
    {
    }

    public MicrosoftGraphEmailService(Office365Config config, GraphServiceClient graphClient)
        : base(config, graphClient)
    {
    }
}
