using System.Collections.Generic;
using RecipeBook.Models;

namespace RecipeBook.Services
{
    public class RecipeService
    {
        private readonly List<Recipe> _recipes = new();
        private int _nextId = 1;

        public Recipe Add(string name, string description)
        {
            var recipe = new Recipe(_nextId++, name, description);
            _recipes.Add(recipe);
            return recipe;
        }

        public List<Recipe> GetAll() => new List<Recipe>(_recipes);
    }
}
