using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LunchPicker.Application.DTOs
{
    public class DashboardStatsDto
    {
        public int TotalSpins { get; set; }
        public int CurrentStreak { get; set; }
        public int RewardPoints { get; set; }
        public int UnredeemedRewards { get; set; }
        public string? MostSpunFood { get; set; }
        public List<RecentSpinDto> RecentSpins { get; set; } = new();
    }

    public class RecentSpinDto
    {
        public string FoodName { get; set; } = string.Empty;
        public string? RestaurantName { get; set; }
        public DateTime SpinDate { get; set; }
    }
}