using System.Collections.Generic;
using System.Threading.Tasks;
using Facet.Connect.Office365.Models;

namespace Facet.Connect.Office365.Services;

public interface IEmailService
{
    Task<IEnumerable<EmailFolder>> GetMailFoldersAsync();
    Task<IEnumerable<EmailMessage>> GetEmailsAsync(string folderId = "inbox", int top = 50);
    Task<IEnumerable<EmailMessage>> GetUnreadEmailsAsync(string folderId);
    Task<EmailMessage?> GetEmailAsync(string messageId);
    Task MoveEmailToDeletedItemsAsync(string messageId);
    Task MoveEmailToFolderAsync(string messageId, string destinationFolderId);
    Task ApplyRuleActionsAsync(string messageId, List<RuleAction> actions);
}

public interface IOffice365EmailService : IEmailService
{
}
