using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LunchPicker.Domain.Enums;

namespace LunchPicker.Domain.Entities
{
    public class UserReward : BaseEntity
    {
        public int UserId { get; set; }
        public RewardType Type { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PointsValue { get; set; }
        public bool IsRedeemed { get; set; } = false;
        public DateTime? RedeemedAt { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}