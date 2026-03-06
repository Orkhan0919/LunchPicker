using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LunchPicker.Application.DTOs;
using LunchPicker.Domain.Entities;
using LunchPicker.Domain.Enums;

namespace LunchPicker.Application.Interfaces
{
    public interface IRestaurantService
    {
        Task<IEnumerable<Restaurant>> GetAllAsync();
        Task<Restaurant?> GetByIdAsync(int id);
        Task<Restaurant> CreateAsync(Restaurant restaurant);
        Task UpdateAsync(Restaurant restaurant);
        Task DeleteAsync(int id);
        Task<IEnumerable<Restaurant>> FilterAsync(FoodCategory? category, PriceRange? priceRange);
    }

    public interface IDecisionEngine
    {
        Task<SpinResultDto> SpinAsync(int userId, MealType mealType);
        Task<IEnumerable<WheelSegmentDto>> GetWheelSegmentsAsync(int userId, MealType mealType);
        Task RecordSpinAsync(int userId, int foodId, int? restaurantId, MealType mealType, bool wasAccepted);
    }

    public interface IMealPlannerService
    {
        Task<IEnumerable<MealPlan>> GetWeekPlanAsync(int userId, DateTime weekStart);
        Task<MealPlan> AddMealAsync(MealPlan plan);
        Task MarkCompletedAsync(int planId);
        Task DeletePlanAsync(int planId);
    }

    public interface IRewardService
    {
        Task<IEnumerable<UserReward>> GetUserRewardsAsync(int userId);
        Task GrantRewardAsync(int userId, RewardType type, string title, int points);
        Task RedeemRewardAsync(int rewardId);
    }

    public interface ISpinHistoryService
    {
        Task<IEnumerable<SpinHistory>> GetRecentSpinsAsync(int userId, int count);
        Task<DashboardStatsDto> GetStatsAsync(int userId);
    }
}