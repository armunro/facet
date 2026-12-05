using System;
using System.Collections.Generic;

namespace Facet.Connect.Office365.Models;

public record EmailMessage(
    string Id,
    string From,
    string FromAddress,
    string Subject,
    string BodyPreview,
    DateTimeOffset ReceivedDateTime,
    string WebLink,
    string? Body = null,
    List<string>? MatchingRules = null,
    bool IsRead = false,
    bool IsFlagged = false,
    List<string>? Categories = null);
