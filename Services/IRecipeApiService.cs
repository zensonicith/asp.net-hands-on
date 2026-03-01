using MyWebApi.Domain.DTOs;
using Refit;

namespace MyWebApi.Services
{
    public interface IRecipeApiService
    {
        [Get("/recipes")]
        Task<RecipeDTO> GetRecipesAsync();
    }
}
