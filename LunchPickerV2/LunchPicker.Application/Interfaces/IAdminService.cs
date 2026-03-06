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
    public interface IAdminService
    {
        Task<IEnumerable<UserManagementDto>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task UpdateUserRoleAsync(int userId, UserRole role);
        Task ToggleUserStatusAsync(int userId);
        Task DeleteUserAsync(int userId);
        Task<Dictionary<string, int>> GetSystemStatsAsync();
    }
}