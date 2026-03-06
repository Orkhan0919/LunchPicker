using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LunchPicker.Application.DTOs;
using LunchPicker.Application.Interfaces;
using LunchPicker.Domain.Entities;
using LunchPicker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LunchPicker.Application.Services
{
    public class DecisionEngine : IDecisionEngine
    {
        private readonly DbContext _db;
        private readonly Random _random = new Random();

        public DecisionEngine(DbContext db)
        {
            _db = db;
        }

        public async Task<SpinResultDto> SpinAsync(int userId, MealType mealType)
        {
          
            var foods = await _db.Set<Food>()
                .Where(f => !f.IsDeleted && f.MealType == mealType)
                .ToListAsync();

            if (!foods.Any())
                throw new Exception("No foods available for this meal type");

           
            var weightedFoods = new List<(Food food, int weight)>();
            foreach (var food in foods)
            {
                int weight = food.IsFavorite ? 3 : 1;
                weightedFoods.Add((food, weight));
            }

            
            int totalWeight = weightedFoods.Sum(x => x.weight);
            int randomValue = _random.Next(totalWeight);

            Food selectedFood = null!;
            int currentWeight = 0;
            foreach (var (food, weight) in weightedFoods)
            {
                currentWeight += weight;
                if (randomValue < currentWeight)
                {
                    selectedFood = food;
                    break;
                }
            }

           
            var restaurant = await _db.Set<Restaurant>()
                .Where(r => r.IsActive && r.Category == selectedFood.Category)
                .OrderBy(r => Guid.NewGuid()) // Random sırala
                .FirstOrDefaultAsync();

         
            var user = await _db.Set<User>().FindAsync(userId);
            if (user != null)
            {
                user.TotalSpins++;

                // Streak yoxla
                if (user.LastSpinDate?.Date == DateTime.UtcNow.Date.AddDays(-1))
                {
                    user.CurrentStreak++;
                }
                else if (user.LastSpinDate?.Date != DateTime.UtcNow.Date)
                {
                    user.CurrentStreak = 1; 
                }

                if (user.CurrentStreak > user.MaxStreak)
                    user.MaxStreak = user.CurrentStreak;

                user.LastSpinDate = DateTime.UtcNow;

               
                int pointsEarned = 0;
                if (user.TotalSpins % 5 == 0)
                {
                    pointsEarned = 50;
                    user.RewardPoints += pointsEarned;
                }

                await _db.SaveChangesAsync();

                return new SpinResultDto
                {
                    FoodId = selectedFood.Id,
                    FoodName = selectedFood.Name,
                    RestaurantId = restaurant?.Id,
                    RestaurantName = restaurant?.Name,
                    RestaurantAddress = restaurant?.Address,
                    PointsEarned = pointsEarned,
                    NewStreak = user.CurrentStreak
                };
            }

            throw new Exception("User not found");
        }

        public async Task<IEnumerable<WheelSegmentDto>> GetWheelSegmentsAsync(int userId, MealType mealType)
        {
            var foods = await _db.Set<Food>()
                .Where(f => !f.IsDeleted && f.MealType == mealType)
                .ToListAsync();

            return foods.Select(f => new WheelSegmentDto
            {
                FoodId = f.Id,
                FoodName = f.Name,
                Category = f.Category.ToString(),
                Weight = f.IsFavorite ? 3 : 1
            });
        }

        public async Task RecordSpinAsync(int userId, int foodId, int? restaurantId, MealType mealType, bool wasAccepted)
        {
            var history = new SpinHistory
            {
                UserId = userId,
                FoodId = foodId,
                RestaurantId = restaurantId,
                MealType = mealType,
                WasAccepted = wasAccepted,
                SpinDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            _db.Set<SpinHistory>().Add(history);
            await _db.SaveChangesAsync();
        }
    }
}