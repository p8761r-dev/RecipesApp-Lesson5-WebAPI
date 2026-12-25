using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Recipes.Entities;

namespace DAL
{
    public class RecipeDAL
    {
        public List<Recipe> GetAll()
        {
            using (var context = new RecipeContext())
            {
                return context.Recipes
                    .Include(r => r.SubCategory)
                    .ToList();
            }
        }

        public void AddNew(Recipe newRecipe)
        {
            using (var context = new RecipeContext())
            {
                context.Recipes.Add(newRecipe);
                context.SaveChanges();
            }
        }
        public Recipe? GetById(int id)
        {
            using (var context = new RecipeContext())
            {
                return context.Recipes.FirstOrDefault(r => r.Id == id);
            }
        }

        public bool Update(Recipe updatedRecipe)
        {
            using (var context = new RecipeContext())
            {
                var existing = context.Recipes.FirstOrDefault(r => r.Id == updatedRecipe.Id);
                if (existing == null) return false;

                existing.Name = updatedRecipe.Name; // התאימי לשדות שקיימים אצלך ב-Recipe
                context.SaveChanges();
                return true;
            }
        }

        public bool Delete(int id)
        {
            using (var context = new RecipeContext())
            {
                var existing = context.Recipes.FirstOrDefault(r => r.Id == id);
                if (existing == null) return false;

                context.Recipes.Remove(existing);
                context.SaveChanges();
                return true;
            }
        }
    }
}
