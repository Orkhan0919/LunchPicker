using System;

namespace LunchPicker.Domain.Entities
{
    public class RestaurantFood : BaseEntity
    {
        public int RestaurantId { get; set; }
        public int FoodId { get; set; }
        public bool IsAvailable { get; set; } = true;
        public decimal? Price { get; set; }
        public string? SpecialOffer { get; set; }

        public Restaurant Restaurant { get; set; } = null!;
        public Food Food { get; set; } = null!;
    }
}