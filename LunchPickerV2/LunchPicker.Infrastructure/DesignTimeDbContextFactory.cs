using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace LunchPicker.Infrastructure.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LunchPickerDbContext>
    {
        public LunchPickerDbContext CreateDbContext(string[] args)
        {
            // Farklı yolları dene
            var basePath = Directory.GetCurrentDirectory();
            
            // Önce API projesinin appsettings.json'ını ara
            var apiPath = Path.Combine(basePath, "..", "LunchPicker.API");
            var infrastructurePath = basePath;
            
            var configuration = new ConfigurationBuilder()
                .SetBasePath(apiPath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .SetBasePath(infrastructurePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            
            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found. " +
                    "Please set it in appsettings.json or appsettings.Development.json");
            }

            var builder = new DbContextOptionsBuilder<LunchPickerDbContext>();
            builder.UseSqlServer(connectionString);

            return new LunchPickerDbContext(builder.Options);
        }
    }
}
