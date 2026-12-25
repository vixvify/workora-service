namespace Workora.Application.Content.Contracts;

public sealed record MembershipPlan(string Id, string Name, string Description, int MonthlyPrice,
    int MeetingHours, bool AllBranches, int? DeskDays = null);
public sealed record Promotion(string Id, string Title, string Offer, string Description, string[] Terms);
public sealed record Faq(string Id, string Question, string Answer);
public sealed record ContactInfo(string Name, string Email, string Address, string? Phone = null);
public sealed record ContactSettings(string? Name, string? Email, string? Address, string? Phone);
