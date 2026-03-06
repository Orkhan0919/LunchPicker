using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LunchPicker.Domain.Enums;

namespace LunchPicker.Domain.Entities
{
    public class Food : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public FoodCategory Category { get; set; }
        public MealType MealType { get; set; }
        public int CalorieEstimate { get; set; }
        public bool IsFavorite { get; set; } = false;
        public bool IsGlobal { get; set; } = true;
        public int? CreatedByUserId { get; set; }
        public int SpinWeight { get; set; } = 1;

        public User? CreatedByUser { get; set; }
        public ICollection<RestaurantFood> RestaurantFoods { get; set; } = new List<RestaurantFood>();

    }
}