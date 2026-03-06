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
    public class AdminService : IAdminService
    {
        private readonly DbContext _db;

        public AdminService(DbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<UserManagementDto>> GetAllUsersAsync()
        {
            return await _db.Set<User>()
                .Where(u => !u.IsDeleted)
                .Select(u => new UserManagementDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    TotalSpins = u.TotalSpins,
                    CreatedAt = u.CreatedAt
                })
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _db.Set<User>().FindAsync(id);
        }

        public async Task UpdateUserRoleAsync(int userId, UserRole role)
        {
            var user = await _db.Set<User>().FindAsync(userId);
            if (user != null)
            {
                user.Role = role;
                user.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        public async Task ToggleUserStatusAsync(int userId)
        {
            var user = await _db.Set<User>().FindAsync(userId);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                user.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _db.Set<User>().FindAsync(userId);
            if (user != null)
            {
                user.IsDeleted = true; // Soft delete
                user.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
        }

        public async Task<Dictionary<string, int>> GetSystemStatsAsync()
        {
            return new Dictionary<string, int>
            {
                { "TotalUsers", await _db.Set<User>().CountAsync(u => !u.IsDeleted) },
                { "TotalFoods", await _db.Set<Food>().CountAsync(f => !f.IsDeleted) },
                { "TotalRestaurants", await _db.Set<Restaurant>().CountAsync(r => !r.IsDeleted) },
                { "TotalSpins", await _db.Set<SpinHistory>().CountAsync() },
                { "ActiveUsers", await _db.Set<User>().CountAsync(u => u.IsActive && !u.IsDeleted) }
            };
        }
    }
}