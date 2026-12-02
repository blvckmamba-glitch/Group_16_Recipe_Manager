// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

namespace RecipeManager
{
    public enum MealCategory
    {
        Breakfast = 1,
        Lunch = 2,
        Dinner = 3,
        Dessert = 4,
        Snack = 5
    }

    public class Ingredient
    {
        public string Name { get; set; } = "";
        public double Quantity { get; set; }
        public string Unit { get; set; } = "";

        public override string ToString()
        {
            return Quantity + " " + Unit + " " + Name;
        }
    }

    public class Recipe
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public MealCategory Category { get; set; }
        public int PrepMinutes { get; set; }
        public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public List<string> Steps { get; set; } = new List<string>();
    }
}