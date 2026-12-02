using System;
using System.Collections.Generic;

namespace RecipeManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StorageService storage = new StorageService();
            RecipeService service = new RecipeService(storage);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== RECIPE MANAGER (GROUP 16) ===");
                Console.WriteLine("1. Add recipe");
                Console.WriteLine("2. List all recipes");
                Console.WriteLine("3. View recipe details");
                Console.WriteLine("4. Search recipes");
                Console.WriteLine("5. Filter by category");
                Console.WriteLine("6. Edit recipe");
                Console.WriteLine("7. Delete recipe");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter option: ");

                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    AddRecipeScreen(service);
                }
                else if (choice == "2")
                {
                    ShowRecipeList(service.GetAll());
                    WaitForEnter();
                }
                else if (choice == "3")
                {
                    ViewDetailsScreen(service);
                }
                else if (choice == "4")
                {
                    SearchScreen(service);
                }
                else if (choice == "5")
                {
                    FilterScreen(service);
                }
                else if (choice == "6")
                {
                    EditRecipeScreen(service);
                }
                else if (choice == "7")
                {
                    DeleteScreen(service);
                }
                else if (choice == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Unknown option.");
                    WaitForEnter();
                }
            }
        }

        static void AddRecipeScreen(RecipeService service)
        {
            Console.Clear();
            Console.WriteLine("--- Add New Recipe ---");

            try
            {
                Recipe recipe = CollectRecipeFromUser();
                service.AddRecipe(recipe);
                Console.WriteLine("\nRecipe saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }

            WaitForEnter();
        }

        static void EditRecipeScreen(RecipeService service)
        {
            Console.Clear();
            Console.WriteLine("--- Edit Recipe ---");
            Console.Write("Enter recipe ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Please enter a valid number for the ID.");
                WaitForEnter();
                return;
            }

            Recipe? existing = service.FindById(id);
            if (existing == null)
            {
                Console.WriteLine("No recipe found with that ID.");
                WaitForEnter();
                return;
            }

            Console.WriteLine("Updating: " + existing.Title);

            try
            {
                Recipe updated = CollectRecipeFromUser();
                service.EditRecipe(id, updated);
                Console.WriteLine("\nRecipe updated.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }

            WaitForEnter();
        }

        static Recipe CollectRecipeFromUser()
        {
            Recipe recipe = new Recipe();

            Console.Write("Title: ");
            recipe.Title = (Console.ReadLine() ?? "").Trim();

            recipe.Category = AskForCategory();
            recipe.PrepMinutes = AskForPositiveInt("Prep time (minutes): ");

            Console.WriteLine("\nIngredients (press Enter on a blank name to stop):");
            while (true)
            {
                Console.Write("Ingredient name: ");
                string name = (Console.ReadLine() ?? "").Trim();
                if (name == "")
                {
                    break;
                }

                double qty = AskForPositiveDouble("Quantity: ");
                Console.Write("Unit (e.g. cups, g, tbsp): ");
                string unit = (Console.ReadLine() ?? "").Trim();

                Ingredient ing = new Ingredient();
                ing.Name = name;
                ing.Quantity = qty;
                ing.Unit = unit;
                recipe.Ingredients.Add(ing);
            }

            Console.WriteLine("\nPreparation steps (press Enter on a blank line to stop):");
            int stepNum = 1;
            while (true)
            {
                Console.Write("Step " + stepNum + ": ");
                string step = (Console.ReadLine() ?? "").Trim();
                if (step == "")
                {
                    break;
                }

                recipe.Steps.Add(step);
                stepNum++;
            }

            return recipe;
        }

        static void ShowRecipeList(List<Recipe> list)
        {
            Console.Clear();
            Console.WriteLine("--- Recipes ---");

            if (list.Count == 0)
            {
                Console.WriteLine("No recipes to show.");
                return;
            }

            foreach (Recipe r in list)
            {
                Console.WriteLine(
                    "#" + r.Id + " | " + r.Title +
                    " | " + r.Category +
                    " | " + r.PrepMinutes + " mins" +
                    " | " + r.Ingredients.Count + " ingredients"
                );
            }
        }

        static void ViewDetailsScreen(RecipeService service)
        {
            Console.Clear();
            Console.Write("Enter recipe ID: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                WaitForEnter();
                return;
            }

            Recipe? recipe = service.FindById(id);
            if (recipe == null)
            {
                Console.WriteLine("Recipe not found.");
                WaitForEnter();
                return;
            }

            Console.WriteLine("\n=== " + recipe.Title + " ===");
            Console.WriteLine("Category: " + recipe.Category);
            Console.WriteLine("Prep Time: " + recipe.PrepMinutes + " minutes");

            Console.WriteLine("\nIngredients:");
            foreach (Ingredient ing in recipe.Ingredients)
            {
                Console.WriteLine("  * " + ing.ToString());
            }

            Console.WriteLine("\nSteps:");
            for (int i = 0; i < recipe.Steps.Count; i++)
            {
                Console.WriteLine("  " + (i + 1) + ". " + recipe.Steps[i]);
            }

            WaitForEnter();
        }

        static void SearchScreen(RecipeService service)
        {
            Console.Clear();
            Console.Write("Search by title or ingredient: ");
            string keyword = Console.ReadLine() ?? "";
            List<Recipe> results = service.Search(keyword);
            ShowRecipeList(results);
            WaitForEnter();
        }

        static void FilterScreen(RecipeService service)
        {
            Console.Clear();
            MealCategory cat = AskForCategory();
            List<Recipe> results = service.FilterByCategory(cat);
            ShowRecipeList(results);
            WaitForEnter();
        }

        static void DeleteScreen(RecipeService service)
        {
            Console.Clear();
            Console.Write("Enter recipe ID to delete: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                WaitForEnter();
                return;
            }

            bool deleted = service.DeleteRecipe(id);
            if (deleted)
            {
                Console.WriteLine("Recipe deleted.");
            }
            else
            {
                Console.WriteLine("Recipe not found.");
            }

            WaitForEnter();
        }

        static MealCategory AskForCategory()
        {
            while (true)
            {
                Console.WriteLine("\nMeal category:");
                Console.WriteLine("1. Breakfast");
                Console.WriteLine("2. Lunch");
                Console.WriteLine("3. Dinner");
                Console.WriteLine("4. Dessert");
                Console.WriteLine("5. Snack");
                Console.Write("Choose (1-5): ");

                if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= 5)
                {
                    return (MealCategory)num;
                }

                Console.WriteLine("Enter a number from 1 to 5.");
            }
        }

        static int AskForPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Enter a whole number greater than 0.");
            }
        }

        static double AskForPositiveDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Enter a valid number greater than 0.");
            }
        }

        static void WaitForEnter()
        {
            Console.WriteLine("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
