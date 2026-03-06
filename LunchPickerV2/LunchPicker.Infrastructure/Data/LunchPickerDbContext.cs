
using LunchPicker.Domain.Entities;
using LunchPicker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

using LunchPicker.Domain.Entities;
using LunchPicker.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net; 

namespace LunchPicker.Infrastructure.Data
{
    public class LunchPickerDbContext : DbContext
    {
        public LunchPickerDbContext(DbContextOptions<LunchPickerDbContext> options)
            : base(options)
        {
        }

      
        public DbSet<User> Users { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<SpinHistory> SpinHistories { get; set; }
        public DbSet<MealPlan> MealPlans { get; set; }
        public DbSet<UserReward> UserRewards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

          
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
                entity.Property(e => e.PasswordHash).IsRequired();

                // Unique indexes
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();

                // Soft delete filter
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

 
            modelBuilder.Entity<Food>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);

                // Foreign key
                entity.HasOne(e => e.CreatedByUser)
                      .WithMany()
                      .HasForeignKey(e => e.CreatedByUserId)
                      .OnDelete(DeleteBehavior.SetNull);

                // Soft delete filter
                entity.HasQueryFilter(e => !e.IsDeleted);
            });

            modelBuilder.Entity<Restaurant>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.HasQueryFilter(e => !e.IsDeleted);
            });


            modelBuilder.Entity<SpinHistory>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Food)
                      .WithMany()
                      .HasForeignKey(e => e.FoodId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Restaurant)
                      .WithMany()
                      .HasForeignKey(e => e.RestaurantId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasQueryFilter(e => !e.IsDeleted);
            });


            modelBuilder.Entity<MealPlan>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Food)
                      .WithMany()
                      .HasForeignKey(e => e.FoodId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Restaurant)
                      .WithMany()
                      .HasForeignKey(e => e.RestaurantId)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasQueryFilter(e => !e.IsDeleted);
            });

    
            modelBuilder.Entity<UserReward>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.HasOne(e => e.User)
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasQueryFilter(e => !e.IsDeleted);
            });


            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@lunchpicker.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    Role = UserRole.Admin,
                    IsActive = true,
                    TotalSpins = 0,
                    CurrentStreak = 0,
                    MaxStreak = 0,
                    RewardPoints = 0,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new User
                {
                    Id = 2,
                    Username = "demo",
                    Email = "demo@lunchpicker.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("demo123"),
                    Role = UserRole.User,
                    IsActive = true,
                    TotalSpins = 12,
                    CurrentStreak = 3,
                    MaxStreak = 5,
                    RewardPoints = 150,
                    LastSpinDate = DateTime.UtcNow.AddDays(-1),
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );

          
            modelBuilder.Entity<Food>().HasData(
                new Food
                {
                    Id = 1,
                    Name = "Pizza",
                    Description = "Classic Italian pizza",
                    Category = FoodCategory.Italian,
                    MealType = MealType.Lunch,
                    CalorieEstimate = 800,
                    IsFavorite = true,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 2,
                    Name = "Salad",
                    Description = "Fresh green salad",
                    Category = FoodCategory.Healthy,
                    MealType = MealType.Lunch,
                    CalorieEstimate = 250,
                    IsFavorite = false,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 3,
                    Name = "Sushi",
                    Description = "Japanese sushi rolls",
                    Category = FoodCategory.Asian,
                    MealType = MealType.Dinner,
                    CalorieEstimate = 500,
                    IsFavorite = true,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 4,
                    Name = "Burger",
                    Description = "Juicy beef burger",
                    Category = FoodCategory.American,
                    MealType = MealType.Lunch,
                    CalorieEstimate = 650,
                    IsFavorite = false,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 5,
                    Name = "Avocado Toast",
                    Description = "Healthy breakfast option",
                    Category = FoodCategory.Healthy,
                    MealType = MealType.Breakfast,
                    CalorieEstimate = 350,
                    IsFavorite = true,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 6,
                    Name = "Tacos",
                    Description = "Mexican street tacos",
                    Category = FoodCategory.Mexican,
                    MealType = MealType.Dinner,
                    CalorieEstimate = 450,
                    IsFavorite = false,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 7,
                    Name = "Ramen",
                    Description = "Japanese noodle soup",
                    Category = FoodCategory.Asian,
                    MealType = MealType.Dinner,
                    CalorieEstimate = 550,
                    IsFavorite = true,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 8,
                    Name = "Grilled Salmon",
                    Description = "Healthy omega-3 rich fish",
                    Category = FoodCategory.Healthy,
                    MealType = MealType.Dinner,
                    CalorieEstimate = 400,
                    IsFavorite = false,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 9,
                    Name = "Pancakes",
                    Description = "Fluffy breakfast pancakes",
                    Category = FoodCategory.American,
                    MealType = MealType.Breakfast,
                    CalorieEstimate = 450,
                    IsFavorite = true,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Food
                {
                    Id = 10,
                    Name = "Chocolate Lava Cake",
                    Description = "Decadent dessert",
                    Category = FoodCategory.Dessert,
                    MealType = MealType.Snack,
                    CalorieEstimate = 600,
                    IsFavorite = false,
                    IsGlobal = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
          
            modelBuilder.Entity<Restaurant>().HasData(
                new Restaurant
                {
                    Id = 1,
                    Name = "Pizza House",
                    Description = "Best pizza in town",
                    Address = "123 Main St, Baku",
                    PhoneNumber = "+994501234567",
                    Category = FoodCategory.Italian,
                    PriceRange = PriceRange.Moderate,
                    Rating = 4.5,
                    IsActive = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "Tokyo Garden",
                    Description = "Authentic Japanese cuisine",
                    Address = "456 Nizami St, Baku",
                    PhoneNumber = "+994501234568",
                    Category = FoodCategory.Asian,
                    PriceRange = PriceRange.Expensive,
                    Rating = 4.8,
                    IsActive = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Restaurant
                {
                    Id = 3,
                    Name = "Burger Bros",
                    Description = "Gourmet burgers",
                    Address = "789 Fountain Square, Baku",
                    PhoneNumber = "+994501234569",
                    Category = FoodCategory.American,
                    PriceRange = PriceRange.Budget,
                    Rating = 4.2,
                    IsActive = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Restaurant
                {
                    Id = 4,
                    Name = "Green Bowl",
                    Description = "Healthy eating paradise",
                    Address = "321 Park Boulevard, Baku",
                    PhoneNumber = "+994501234570",
                    Category = FoodCategory.Healthy,
                    PriceRange = PriceRange.Moderate,
                    Rating = 4.6,
                    IsActive = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Restaurant
                {
                    Id = 5,
                    Name = "El Rancho",
                    Description = "Mexican street food",
                    Address = "555 Sahil Garden, Baku",
                    PhoneNumber = "+994501234571",
                    Category = FoodCategory.Mexican,
                    PriceRange = PriceRange.Budget,
                    Rating = 4.3,
                    IsActive = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Restaurant
                {
                    Id = 6,
                    Name = "Ocean Breeze",
                    Description = "Fresh seafood daily",
                    Address = "888 Seaside Promenade, Baku",
                    PhoneNumber = "+994501234572",
                    Category = FoodCategory.Healthy,
                    PriceRange = PriceRange.Premium,
                    Rating = 4.9,
                    IsActive = true,
                    SpinWeight = 1,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}