using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LunchPicker.Domain.Enums;

namespace LunchPicker.Application.DTOs
{
    public class UserManagementDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public int TotalSpins { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SpinResultDto
    {
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public int? RestaurantId { get; set; }
        public string? RestaurantName { get; set; }
        public string? RestaurantAddress { get; set; }
        public int PointsEarned { get; set; }
        public int NewStreak { get; set; }
    }

    public class WheelSegmentDto
    {
        public int FoodId { get; set; }
        public string FoodName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Weight { get; set; }
    }
}
