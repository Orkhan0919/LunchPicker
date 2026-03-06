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

    public class RestaurantService : IRestaurantService
    {
        private readonly DbContext _db;

        public RestaurantService(DbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Restaurant>> GetAllAsync()
        {
            return await _db.Set<Restaurant>()
                .Where(r => !r.IsDeleted)
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<Restaurant?> GetByIdAsync(int id)
        {
            return await _db.Set<Restaurant>().FindAsync(id);
        }

        public async Task<Restaurant> CreateAsync(Restaurant restaurant)
        {
            restaurant.CreatedAt = DateTime.UtcNow;
            _db.Set<Restaurant>().Add(restaurant);
            await _db.SaveChangesAsync();
            return restaurant;
        }

        public async Task UpdateAsync(Restaurant restaurant)
        {
            restaurant.UpdatedAt = DateTime.UtcNow;
            _db.Set<Restaurant>().Update(restaurant);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var restaurant = await _db.Set<Restaurant>().FindAsync(id);
            if (restaurant != null)
            {
                restaurant.IsDeleted = true;
                restaurant.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Restaurant>> FilterAsync(FoodCategory? category, PriceRange? priceRange)
        {
            var query = _db.Set<Restaurant>().Where(r => !r.IsDeleted);

            if (category.HasValue)
                query = query.Where(r => r.Category == category.Value);

            if (priceRange.HasValue)
                query = query.Where(r => r.PriceRange == priceRange.Value);

            return await query.OrderBy(r => r.Name).ToListAsync();
        }
    }


    public class MealPlannerService : IMealPlannerService
    {
        private readonly DbContext _db;

        public MealPlannerService(DbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<MealPlan>> GetWeekPlanAsync(int userId, DateTime weekStart)
        {
            var weekEnd = weekStart.AddDays(7);
            return await _db.Set<MealPlan>()
                .Include(m => m.Food)
                .Include(m => m.Restaurant)
                .Where(m => m.UserId == userId && m.PlannedDate >= weekStart && m.PlannedDate < weekEnd)
                .OrderBy(m => m.PlannedDate)
                .ToListAsync();
        }

        public async Task<MealPlan> AddMealAsync(MealPlan plan)
        {
            plan.CreatedAt = DateTime.UtcNow;
            _db.Set<MealPlan>().Add(plan);
            await _db.SaveChangesAsync();
            return plan;
        }

        public async Task MarkCompletedAsync(int planId)
        {
            var plan = await _db.Set<MealPlan>().FindAsync(planId);
            if (plan != null)
            {
                plan.IsCompleted = true;
                plan.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        public async Task DeletePlanAsync(int planId)
        {
            var plan = await _db.Set<MealPlan>().FindAsync(planId);
            if (plan != null)
            {
                plan.IsDeleted = true;
                plan.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }
    }

 
    public class RewardService : IRewardService
    {
        private readonly DbContext _db;

        public RewardService(DbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<UserReward>> GetUserRewardsAsync(int userId)
        {
            return await _db.Set<UserReward>()
                .Where(r => r.UserId == userId && !r.IsDeleted)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task GrantRewardAsync(int userId, RewardType type, string title, int points)
        {
            var reward = new UserReward
            {
                UserId = userId,
                Type = type,
                Title = title,
                Description = $"Earned {points} points!",
                PointsValue = points,
                CreatedAt = DateTime.UtcNow
            };

            _db.Set<UserReward>().Add(reward);
            await _db.SaveChangesAsync();
        }

        public async Task RedeemRewardAsync(int rewardId)
        {
            var reward = await _db.Set<UserReward>().FindAsync(rewardId);
            if (reward != null && !reward.IsRedeemed)
            {
                reward.IsRedeemed = true;
                reward.RedeemedAt = DateTime.UtcNow;
                reward.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }
    }

  
    public class SpinHistoryService : ISpinHistoryService
    {
        private readonly DbContext _db;

        public SpinHistoryService(DbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<SpinHistory>> GetRecentSpinsAsync(int userId, int count)
        {
            return await _db.Set<SpinHistory>()
                .Include(s => s.Food)
                .Include(s => s.Restaurant)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.SpinDate)
                .Take(count)
                .ToListAsync();
        }

        public async Task<DashboardStatsDto> GetStatsAsync(int userId)
        {
            var user = await _db.Set<User>().FindAsync(userId);
            var recentSpins = await GetRecentSpinsAsync(userId, 5);
            var unredeemed = await _db.Set<UserReward>()
                .CountAsync(r => r.UserId == userId && !r.IsRedeemed && !r.IsDeleted);

          
            var mostSpun = await _db.Set<SpinHistory>()
                .Where(s => s.UserId == userId)
                .GroupBy(s => s.FoodId)
                .OrderByDescending(g => g.Count())
                .Select(g => g.First().Food.Name)
                .FirstOrDefaultAsync();

            return new DashboardStatsDto
            {
                TotalSpins = user?.TotalSpins ?? 0,
                CurrentStreak = user?.CurrentStreak ?? 0,
                RewardPoints = user?.RewardPoints ?? 0,
                UnredeemedRewards = unredeemed,
                MostSpunFood = mostSpun,
                RecentSpins = recentSpins.Select(s => new RecentSpinDto
                {
                    FoodName = s.Food.Name,
                    RestaurantName = s.Restaurant?.Name,
                    SpinDate = s.SpinDate
                }).ToList()
            };
        }
    }
}
