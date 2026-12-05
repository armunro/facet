namespace Facet.Connect.Office365.Models;

public record MailFolderDto(
    string Id,
    string DisplayName,
    int? TotalItemCount = 0,
    int? UnreadItemCount = 0,
    string? ParentFolderId = null,
    int? ChildFolderCount = 0);
