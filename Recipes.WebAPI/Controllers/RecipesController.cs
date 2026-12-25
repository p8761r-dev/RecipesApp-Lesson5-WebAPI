using BL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Recipes.Entities;

namespace Recipes.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController : ControllerBase
    {
        private readonly RecipeBL _recipeBL = new RecipeBL();

        [HttpGet]
        public ActionResult<List<Recipe>> GetAll()
        {
            return Ok(_recipeBL.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<Recipe> GetById(int id)
        {
            var recipe = _recipeBL.GetById(id);
            if (recipe == null)
                return NotFound();
            return Ok(recipe);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Recipe recipe)
        {
            bool update = _recipeBL.Update(recipe);
            if (!update)
                return NotFound();
            return Ok(recipe);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            bool deleted = _recipeBL.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }

        [HttpPut]
        public IActionResult Update([FromBody] Recipe updateRecipe)
        {
            if (updateRecipe == null || updateRecipe.Id <= 0)
                return BadRequest("נתוני מתכון או מזהה לא תקינים.");

            var isUpdated = _recipeBL.Update(updateRecipe);
            if (!isUpdated)
                return NotFound($"לא נמצא מתכון עם מזהה {updateRecipe.Id}.");

            return NoContent();
        }
    }
}
