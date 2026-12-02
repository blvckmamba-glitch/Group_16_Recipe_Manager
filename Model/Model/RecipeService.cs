using System;
using System.Collections.Generic;

namespace RecipeManager
{
    public class RecipeService
    {
        private readonly List<Recipe> recipes;
        private readonly StorageService storage;

        public RecipeService(StorageService StorageService)
        {
            storage = storageService;
            recipes = storage.LoadFromFile();
        }

        public void AddRecipe(Recipe recipe)
        {
            ValidateRecipe(recipe);

            int nextId = 1;
            foreach (Recipe item in recipes)
            {
                if (item.Id >= nextId)
                {
                    nextId = item.Id + 1;
                }
            }

            recipe.Id = nextId;
            recipes.Add(recipe);
            storage.SaveToFile(recipes);
        }

        public List<Recipe> GetAll()
        {
            return recipes;
        }

        public Recipe? FindById(int id)
        {
            foreach (Recipe item in recipes)
            {
                if (item.Id == id)
                {
                    return item;
                }
            }
            return null;
        }

        public bool EditRecipe(int id, Recipe updatedData)
        {
            Recipe? existing = FindById(id);
            if (existing == null)
            {
                return false;
            }

            ValidateRecipe(updatedData);

            existing.Title = updatedData.Title;
            existing.Category = updatedData.Category;
            existing.PrepMinutes = updatedData.PrepMinutes;
            existing.Ingredients = updatedData.Ingredients;
            existing.Steps = updatedData.Steps;

            storage.SaveToFile(recipes);
            return true;
        }

        public bool DeleteRecipe(int id)
        {
            Recipe? target = FindById(id);
            if (target == null)
            {
                return false;
            }

            recipes.Remove(target);
            storage.SaveToFile(recipes);
            return true;
        }

        public List<Recipe> Search(string query)
        {
            List<Recipe> matches = new List<Recipe>();
            string cleanQuery = query.Trim().ToLower();

            if (cleanQuery == "")
            {
                return new List<Recipe>(recipes);
            }

            foreach (Recipe recipe in recipes)
            {
                bool titleMatch = recipe.Title.ToLower().Contains(cleanQuery);
                bool ingredientMatch = false;

                foreach (Ingredient ing in recipe.Ingredients)
                {
                    if (ing.Name.ToLower().Contains(cleanQuery))
                    {
                        ingredientMatch = true;
                        break;
                    }
                }

                if (titleMatch || ingredientMatch)
                {
                    matches.Add(recipe);
                }
            }

            return matches;
        }

        public List<Recipe> FilterByCategory(MealCategory category)
        {
            List<Recipe> filtered = new List<Recipe>();

            foreach (Recipe recipe in recipes)
            {
                if (recipe.Category == category)
                {
                    filtered.Add(recipe);
                }
            }

            return filtered;
        }

        private void ValidateRecipe(Recipe recipe)
        {
            if (string.IsNullOrWhiteSpace(recipe.Title))
            {
                throw new ArgumentException("Recipe title is required.");
            }

            if (recipe.PrepMinutes <= 0)
            {
                throw new ArgumentException("Prep time must be greater than zero.");
            }

            if (recipe.Ingredients.Count == 0)
            {
                throw new ArgumentException("Add at least one ingredient.");
            }

            if (recipe.Steps.Count == 0)
            {
                throw new ArgumentException("Add at least one preparation step.");
            }
        }
    }
}