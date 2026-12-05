using System.Collections.Generic;
using System.Threading.Tasks;
using Facet.Connect.Office365.Models;

namespace Facet.Connect.Office365.Services;

public interface IEmailService
{
    Task<IEnumerable<MailFolderDto>> GetMailFoldersAsync();
    Task<IEnumerable<EmailDto>> GetEmailsAsync(string folderId = "inbox", int top = 50);
    Task<IEnumerable<EmailDto>> GetUnreadEmailsAsync(string folderId);
    Task<EmailDto?> GetEmailAsync(string messageId);
    Task MoveEmailToDeletedItemsAsync(string messageId);
    Task MoveEmailToFolderAsync(string messageId, string destinationFolderId);
    Task ApplyRuleActionsAsync(string messageId, List<RuleAction> actions);
}

public interface IOffice365EmailService : IEmailService
{
}
