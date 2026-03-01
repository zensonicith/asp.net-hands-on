using MyWebApi.Domain.Model;
using System.Text.Json.Serialization;

namespace MyWebApi.Domain.DTOs
{
    public class RecipeDTO
    {
        [JsonPropertyName("recipes")]
        public List<Recipe> Recipes { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("skip")]
        public int Skip { get; set; }

        [JsonPropertyName("limit")]
        public int Limit { get; set; }
    }
}
