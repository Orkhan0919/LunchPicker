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
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public async Task<SpinResultDto> SpinAsync(int userId, MealType mealType)
        {
            // User kontrolü
            var user = await _db.Set<User>().FindAsync(userId);
            if (user == null)
                throw new Exception("User not found");

            // Foods kontrolü
            var foods = await _db.Set<Food>()
                .Where(f => !f.IsDeleted && f.MealType == mealType)
                .ToListAsync();

            if (foods == null || !foods.Any())
                throw new Exception($"No foods available for {mealType}");

            // Weighted random selection
            var weightedFoods = new List<(Food food, int weight)>();
            foreach (var food in foods)
            {
                int weight = food.IsFavorite ? 3 : (food.SpinWeight > 0 ? food.SpinWeight : 1);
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

            if (selectedFood == null)
                selectedFood = foods.First(); // Fallback

            // Restaurant seçimi (optional)
            Restaurant? restaurant = null;
            try
            {
                restaurant = await _db.Set<Restaurant>()
                    .Where(r => r.IsActive && r.Category == selectedFood.Category)
                    .OrderBy(r => Guid.NewGuid())
                    .FirstOrDefaultAsync();
            }
            catch (Exception)
            {
                // Restaurant bulunamazsa sorun değil
            }

            // Kullanıcı istatistiklerini güncelle
            user.TotalSpins++;

            // Streak hesapla
            var today = DateTime.UtcNow.Date;
            if (user.LastSpinDate.HasValue)
            {
                var lastSpinDate = user.LastSpinDate.Value.Date;
                if (lastSpinDate == today.AddDays(-1))
                {
                    user.CurrentStreak++;
                }
                else if (lastSpinDate < today.AddDays(-1))
                {
                    user.CurrentStreak = 1;
                }
                // Aynı gün içinde tekrar spin atarsa streak değişmez
            }
            else
            {
                user.CurrentStreak = 1;
            }

            if (user.CurrentStreak > user.MaxStreak)
                user.MaxStreak = user.CurrentStreak;

            user.LastSpinDate = DateTime.UtcNow;

            // Points hesapla
            int pointsEarned = 10; // Base points
            
            // Streak bonus
            if (user.CurrentStreak >= 3)
                pointsEarned += 5;
            if (user.CurrentStreak >= 7)
                pointsEarned += 10;
            
            // Lucky bonus (random)
            if (_random.Next(100) < 10) // 10% chance
                pointsEarned += 20;

            user.RewardPoints += pointsEarned;

            await _db.SaveChangesAsync();

            // SpinHistory'ye kaydet
            try
            {
                var history = new SpinHistory
                {
                    UserId = userId,
                    FoodId = selectedFood.Id,
                    RestaurantId = restaurant?.Id,
                    MealType = mealType,
                    WasAccepted = true,
                    SpinDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };
                _db.Set<SpinHistory>().Add(history);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log error but don't fail the spin
                Console.WriteLine($"Failed to save spin history: {ex.Message}");
            }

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

        public async Task<IEnumerable<WheelSegmentDto>> GetWheelSegmentsAsync(int userId, MealType mealType)
        {
            var foods = await _db.Set<Food>()
                .Where(f => !f.IsDeleted && f.MealType == mealType)
                .ToListAsync();

            if (foods == null || !foods.Any())
                return new List<WheelSegmentDto>();

            return foods.Select(f => new WheelSegmentDto
            {
                FoodId = f.Id,
                FoodName = f.Name,
                Category = f.Category.ToString(),
                Weight = f.IsFavorite ? 3 : (f.SpinWeight > 0 ? f.SpinWeight : 1)
            });
        }

        public async Task RecordSpinAsync(int userId, int foodId, int? restaurantId, MealType mealType, bool wasAccepted)
        {
            try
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

                await _db.Set<SpinHistory>().AddAsync(history);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log but don't throw
                Console.WriteLine($"Failed to record spin: {ex.Message}");
            }
        }
    }
}
