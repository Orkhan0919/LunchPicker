using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LunchPicker.Application.Interfaces;
using LunchPicker.Domain.Entities;
using LunchPicker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace LunchPicker.Application.Services
{
    public class FoodService : IFoodService
    {
        private readonly DbContext _db;

        public FoodService(DbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Food>> GetAllAsync()
        {
            return await _db.Set<Food>()
                .Where(f => !f.IsDeleted)
                .OrderBy(f => f.Name)
                .ToListAsync();
        }

        public async Task<Food?> GetByIdAsync(int id)
        {
            return await _db.Set<Food>().FindAsync(id);
        }

        public async Task<Food> CreateAsync(Food food)
        {
            food.CreatedAt = DateTime.UtcNow;
            _db.Set<Food>().Add(food);
            await _db.SaveChangesAsync();
            return food;
        }

        public async Task UpdateAsync(Food food)
        {
            food.UpdatedAt = DateTime.UtcNow;
            _db.Set<Food>().Update(food);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var food = await _db.Set<Food>().FindAsync(id);
            if (food != null)
            {
                food.IsDeleted = true; 
                food.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        public async Task ToggleFavoriteAsync(int id)
        {
            var food = await _db.Set<Food>().FindAsync(id);
            if (food != null)
            {
                food.IsFavorite = !food.IsFavorite;
                food.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Food>> GetByMealTypeAsync(MealType mealType)
        {
            return await _db.Set<Food>()
                .Where(f => !f.IsDeleted && f.MealType == mealType)
                .ToListAsync();
        }
    }
}