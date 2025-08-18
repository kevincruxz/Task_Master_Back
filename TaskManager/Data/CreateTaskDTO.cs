using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TaskManager.Data
{
    public class CreateTaskDTO
    {
        [Required, JsonPropertyName("title")]
        public string Title { get; set; } = default!;

        [Required, JsonPropertyName("description")]
        public string Description { get; set; } = default!;

        [JsonPropertyName("userId")]
        public int UserId { get; set; }
    }
}
