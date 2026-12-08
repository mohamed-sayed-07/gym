using DocumentFormat.OpenXml.InkML;
using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace Gym_Mangement_System
{
    public  static class ProgramExtension
    {
        public static async Task<WebApplication> MigrationAndSeedDataAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if((await dbcontext.Database.GetPendingMigrationsAsync()).Any())
            {
                await dbcontext.Database.MigrateAsync();
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.seedAsync(dbcontext, folderPath);
            return app;
        }
            
    }
}
