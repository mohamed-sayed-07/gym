using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using System.Text.Json;

namespace Gym_Mangement_System.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task seedAsync(GymDbContext dbcontext, string SeedPath, CancellationToken ct = default)
        {
            try
            {
                if (!dbcontext.Plans.Any())
                {
                    var plans = LoadDataFromJson<Plan>("Plans.json", SeedPath);
                    dbcontext.AddRange(plans);
                    await dbcontext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while seeding data: {ex.Message}");
            }
        }
        private static IEnumerable<T> LoadDataFromJson<T>(string FileName,string FolderPath)
        {
         var filePath = Path.Combine(FolderPath, FileName);
            if(!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"The file {filePath} was not found.");
                }
                var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData) ?? [];
        }
    }
}
