using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kapeccino_test;

public enum UserRole
{
    Customer,
    Staff,
    Admin
}

public sealed class LoyaltyAccount
{
    public string Username { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string PinOrPassword { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    public int Stamps { get; set; }
    public List<int> ClaimedMilestones { get; set; } = new();
}

public sealed class MilestoneReward
{
    public int Slot { get; set; }
    public string Title { get; set; } = string.Empty;
    public string BadgeText { get; set; } = string.Empty;
}

public sealed class ActivityLogEntry
{
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public string Actor { get; set; } = string.Empty;
    public string TargetCustomer { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
}

public sealed class LoyaltyDatabase
{
    public bool AllowStaffStampOverride { get; set; } = true;
    public bool AllowStaffRewardClaim { get; set; } = true;
    public List<LoyaltyAccount> Accounts { get; set; } = new();
    public List<MilestoneReward> Milestones { get; set; } = new();
    public List<ActivityLogEntry> Logs { get; set; } = new();
}