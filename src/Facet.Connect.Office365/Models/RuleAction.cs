namespace Facet.Connect.Office365.Models;

public class RuleAction
{
    public ActionType Type { get; set; }
    public string? Value { get; set; }
}

public enum ActionType
{
    Star,
    AddCategory,
    Archive,
    Move,
    MarkAsRead,
    ClearFlag
}
