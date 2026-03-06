using System;
using LunchPicker.Domain.Enums;

namespace LunchPicker.Domain.Entities
{
    public class RewardDefinition : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public RewardType Type { get; set; }
        public int PointsCost { get; set; }
        public string? IconUrl { get; set; }
        public int? DiscountPercentage { get; set; }
        public string? PromoCode { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidUntil { get; set; }
        public int MaxRedemptions { get; set; } = -1; 
        public bool IsActive { get; set; } = true;
    }
}