using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LunchPicker.Domain.Enums;

namespace LunchPicker.Domain.Entities
{
    public class Restaurant : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Website { get; set; }
        public string? ImageUrl { get; set; }
        public FoodCategory Category { get; set; }
        public PriceRange PriceRange { get; set; }
        public double Rating { get; set; } = 0.0;
        public bool IsActive { get; set; } = true;
        public int SpinWeight { get; set; } = 1;
        public ICollection<RestaurantFood> RestaurantFoods { get; set; } = new List<RestaurantFood>();

    }
}