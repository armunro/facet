using System;
using System.Collections.Generic;
using Facet.Connect.Office365.Models;
using Xunit;

namespace Facet.Connect.Office365.Tests;

public class ModelsTests
{
    [Fact]
    public void EmailDto_InitializesPropertiesCorrectly()
    {
        var now = DateTimeOffset.UtcNow;
        var categories = new List<string> { "Work", "Urgent" };
        var matchingRules = new List<string> { "Rule1" };

        var email = new EmailMessage(
            Id: "msg-123",
            From: "John Doe",
            FromAddress: "john@example.com",
            Subject: "Project Update",
            BodyPreview: "Here is the latest update...",
            ReceivedDateTime: now,
            WebLink: "https://outlook.office.com/mail/id/msg-123",
            Body: "Full html body",
            MatchingRules: matchingRules,
            IsRead: true,
            IsFlagged: true,
            Categories: categories
        );

        Assert.Equal("msg-123", email.Id);
        Assert.Equal("John Doe", email.From);
        Assert.Equal("john@example.com", email.FromAddress);
        Assert.Equal("Project Update", email.Subject);
        Assert.Equal("Here is the latest update...", email.BodyPreview);
        Assert.Equal(now, email.ReceivedDateTime);
        Assert.Equal("https://outlook.office.com/mail/id/msg-123", email.WebLink);
        Assert.Equal("Full html body", email.Body);
        Assert.True(email.IsRead);
        Assert.True(email.IsFlagged);
        Assert.Equal(categories, email.Categories);
        Assert.Equal(matchingRules, email.MatchingRules);
    }

    [Fact]
    public void MailFolderDto_DefaultValues_AreCorrect()
    {
        var folder = new EmailFolder(
            Id: "folder-1",
            DisplayName: "Inbox"
        );

        Assert.Equal("folder-1", folder.Id);
        Assert.Equal("Inbox", folder.DisplayName);
        Assert.Equal(0, folder.TotalItemCount);
        Assert.Equal(0, folder.UnreadItemCount);
        Assert.Null(folder.ParentFolderId);
        Assert.Equal(0, folder.ChildFolderCount);
    }

    [Fact]
    public void RuleAction_CanSetProperties()
    {
        var action = new RuleAction
        {
            Type = ActionType.Move,
            Value = "Archive/2026"
        };

        Assert.Equal(ActionType.Move, action.Type);
        Assert.Equal("Archive/2026", action.Value);
    }

    [Theory]
    [InlineData(ActionType.Star)]
    [InlineData(ActionType.AddCategory)]
    [InlineData(ActionType.Archive)]
    [InlineData(ActionType.Move)]
    [InlineData(ActionType.MarkAsRead)]
    [InlineData(ActionType.ClearFlag)]
    public void ActionType_ContainsExpectedEnums(ActionType type)
    {
        Assert.True(Enum.IsDefined(typeof(ActionType), type));
    }
}
