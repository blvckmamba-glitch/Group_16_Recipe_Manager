using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace RecipeManager
{
    public class StorageService
    {
        private readonly string _filePath = "recipes.json";

        public void SaveRecipes(List<Recipe> recipes)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(recipes, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Storage Error] Could not save recipes: {ex.Message}");
            }
        }

        public List<Recipe> LoadRecipes()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<Recipe>();
                }

                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<Recipe>>(json) ?? new List<Recipe>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Storage Error] Could not load recipes: {ex.Message}");
                return new List<Recipe>();
            }
        }
    }
}
