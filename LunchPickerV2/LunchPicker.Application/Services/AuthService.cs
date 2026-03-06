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
using BCrypt.Net;

namespace LunchPicker.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly DbContext _db;

        public AuthService(DbContext db)
        {
            _db = db;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
           
            var user = await _db.Set<User>()
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

           
            if (!user.IsActive)
                return null;

            return new AuthResponseDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Token = $"simple-token-{user.Id}" 
            };
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
         
            var exists = await _db.Set<User>()
                .AnyAsync(u => u.Email == dto.Email);

            if (exists)
                throw new Exception("Email already in use");

            
            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = UserRole.User,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

           
            _db.Set<User>().Add(user);
            await _db.SaveChangesAsync();

          
            return new AuthResponseDto
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Token = $"simple-token-{user.Id}"
            };
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            
            return await Task.FromResult(token.StartsWith("simple-token-"));
        }
    }
}