using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LunchPicker.Domain.Enums;

namespace LunchPicker.Domain.Entities
{
    public class MealPlan : BaseEntity
    {
        public int UserId { get; set; }
        public int FoodId { get; set; }
        public int? RestaurantId { get; set; }
        public MealType MealType { get; set; }
        public DateTime PlannedDate { get; set; }
        public bool IsCompleted { get; set; } = false;
        public string? Notes { get; set; }

        // Navigation
        public User User { get; set; } = null!;
        public Food Food { get; set; } = null!;
        public Restaurant? Restaurant { get; set; }
    }
}