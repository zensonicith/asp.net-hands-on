using Microsoft.AspNetCore.Mvc;
using MyWebApi.Domain.DTOs;
using MyWebApi.Services;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipesController(IRecipeApiService recipeApi) : ControllerBase
    {
        private readonly IRecipeApiService _recipeApi = recipeApi;

        [HttpGet]
        public async Task<ActionResult<RecipeDTO>> GetRecipes()
        {
            // Refit handles the actual HTTP call here
            var response = await _recipeApi.GetRecipesAsync();
            return Ok(response);
        }
    }
}