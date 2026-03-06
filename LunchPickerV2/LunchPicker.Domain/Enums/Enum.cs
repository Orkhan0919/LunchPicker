using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LunchPicker.Domain.Enums
{
    public enum UserRole { User = 1, Admin = 2 }
    public enum MealType { Breakfast = 1, Lunch = 2, Dinner = 3, Snack = 4 }
    public enum FoodCategory { Italian = 1, Asian = 2, American = 3, Mexican = 4, Mediterranean = 5, Healthy = 6, FastFood = 7, Dessert = 8, Other = 9 }
    public enum PriceRange { Budget = 1, Moderate = 2, Expensive = 3, Premium = 4 }
    public enum RewardType { Points = 1, Badge = 2, Discount = 3, FreeItem = 4 }
}