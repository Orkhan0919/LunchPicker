using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using LunchPicker.Domain.Entities;
using LunchPicker.Domain.Enums;

namespace LunchPicker.Application.Interfaces
{
    public interface IFoodService
    {
        Task<IEnumerable<Food>> GetAllAsync();
        Task<Food?> GetByIdAsync(int id);
        Task<Food> CreateAsync(Food food);
        Task UpdateAsync(Food food);
        Task DeleteAsync(int id);
        Task ToggleFavoriteAsync(int id);
        Task<IEnumerable<Food>> GetByMealTypeAsync(MealType mealType);
    }
}