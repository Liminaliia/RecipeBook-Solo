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

        public bool UpdateDescription(int id, string newDescription)
        {
            var recipe = _recipes.Find(r => r.Id == id);
            if (recipe == null) return false;
            recipe.Description = newDescription;
            return true;
        }

        public List<Recipe> FindByName(string query)
        {
            return _recipes.FindAll(r =>
                r.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        public bool Delete(int id)
        {
            var recipe = _recipes.Find(r => r.Id == id);
            if (recipe == null) return false;
            _recipes.Remove(recipe);
            return true;
        }
    }
}
