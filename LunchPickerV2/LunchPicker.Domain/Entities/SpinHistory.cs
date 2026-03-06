using LunchPicker.Domain.Enums;

namespace LunchPicker.Domain.Entities
{
    public class SpinHistory : BaseEntity
    {
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public int? RestaurantId { get; set; }
        public MealType MealType { get; set; }
        public bool WasAccepted { get; set; }
        public DateTime SpinDate { get; set; } = DateTime.UtcNow;
        public int PointsEarned { get; set; } = 0;
        public int StreakAtTime { get; set; } = 0;
        public bool IsBonus { get; set; } = false;
        public string? BonusReason { get; set; }

        // Navigation
        public virtual User? User { get; set; }
        public virtual Food? Food { get; set; }
        public virtual Restaurant? Restaurant { get; set; }
    }
}
