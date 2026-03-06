using System;
using LunchPicker.Domain.Enums;

namespace LunchPicker.Domain.Entities
{
    public class UserReward : BaseEntity
    {
        public int UserId { get; set; }
        public int RewardDefinitionId { get; set; } // Yeni eklenen
        public RewardType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PointsValue { get; set; }
        public bool IsRedeemed { get; set; } = false;
        public DateTime? RedeemedAt { get; set; }
        public DateTime? ExpiryDate { get; set; } 
        public User User { get; set; } = null!;
        public RewardDefinition RewardDefinition { get; set; } = null!; // Yeni eklenen
    }
}