using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        // Navigation
        public User User { get; set; } = null!;
        public Food Food { get; set; } = null!;
        public Restaurant? Restaurant { get; set; }
    }
}