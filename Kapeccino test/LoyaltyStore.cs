using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;

namespace Kapeccino_test;

public sealed class LoyaltyStore
{
    private static readonly string DataFilePath = Path.Combine(
        AppContext.BaseDirectory,
        "kapeccino_data.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public LoyaltyDatabase Data { get; private set; }

    public LoyaltyStore()
    {
        Data = LoadOrCreateDefault();
    }

    public void Save()
    {
        File.WriteAllText(DataFilePath, JsonSerializer.Serialize(Data, JsonOptions));
    }

    public void AddLog(string actor, string targetCustomer, string action)
    {
        Data.Logs.Insert(0, new ActivityLogEntry
        {
            Timestamp = DateTime.Now,
            Actor = actor,
            TargetCustomer = targetCustomer,
            Action = action
        });

        if (Data.Logs.Count > 150)
        {
            Data.Logs.RemoveRange(150, Data.Logs.Count - 150);
        }

        Save();
    }

    private static LoyaltyDatabase LoadOrCreateDefault()
    {
        if (File.Exists(DataFilePath))
        {
            try
            {
                string json = File.ReadAllText(DataFilePath);
                var loaded = JsonSerializer.Deserialize<LoyaltyDatabase>(json);
                if (loaded is not null && loaded.Accounts.Count > 0 && loaded.Milestones.Count > 0)
                {
                    return loaded;
                }
            }
            catch
            {
                // Fall back to fresh default data if JSON file is corrupted.
            }
        }

        var db = new LoyaltyDatabase
        {
            AllowStaffStampOverride = true,
            AllowStaffRewardClaim = true,
            Accounts = new List<LoyaltyAccount>
            {
                new()
                {
                    Username = "maya",
                    DisplayName = "Maya Santos",
                    PinOrPassword = "1234",
                    Role = UserRole.Customer,
                    Stamps = 7,
                    ClaimedMilestones = new List<int> { 5 }
                },
                new()
                {
                    Username = "leo",
                    DisplayName = "Leo Reyes",
                    PinOrPassword = "1234",
                    Role = UserRole.Customer,
                    Stamps = 10,
                    ClaimedMilestones = new List<int> { 5 }
                },
                new()
                {
                    Username = "barista",
                    DisplayName = "Camille (Staff)",
                    PinOrPassword = "staff",
                    Role = UserRole.Staff,
                    Stamps = 3
                },
                new()
                {
                    Username = "admin",
                    DisplayName = "Cafe Owner (Admin)",
                    PinOrPassword = "admin",
                    Role = UserRole.Admin,
                    Stamps = 0
                }
            },
            Milestones = new List<MilestoneReward>
            {
                new() { Slot = 5, Title = "Butter Cookie Treat", BadgeText = "COOKIE" },
                new() { Slot = 10, Title = "Free Signature Drink", BadgeText = "FREE DRINK!" },
                new() { Slot = 15, Title = "Pastry + Brew Combo", BadgeText = "COMBO" },
                new() { Slot = 20, Title = "Grand Kapeccino Adventure Box", BadgeText = "GRAND PRIZE" }
            },
            Logs = new List<ActivityLogEntry>
            {
                new()
                {
                    Timestamp = DateTime.Now.AddMinutes(-18),
                    Actor = "System",
                    TargetCustomer = "Maya Santos",
                    Action = "Initialized Kapeccino's Adventure loyalty card (7/20 stamps)."
                }
            }
        };

        File.WriteAllText(DataFilePath, JsonSerializer.Serialize(db, JsonOptions));
        return db;
    }
}