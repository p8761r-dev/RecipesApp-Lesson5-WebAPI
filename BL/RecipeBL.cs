using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using Recipes.Entities;

namespace BL
{
    public class RecipeBL
    {
        private readonly RecipeDAL _recipeDal = new RecipeDAL();

        public List<Recipe> GetAll()
        {
            return _recipeDal.GetAll();
        }

        public void AddNew(Recipe newRecipe)
        {
            _recipeDal.AddNew(newRecipe);
        }

        public Recipe? GetById(int id)
        {
            return _recipeDal.GetById(id);
        }

        public bool Update(Recipe recipe)
        {
            return _recipeDal.Update(recipe);
        }

        public bool Delete(int id)
        {
            return _recipeDal.Delete(id);
        }
    }
}
