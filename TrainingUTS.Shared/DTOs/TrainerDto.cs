using System.Text.Json.Serialization;

namespace TrainingUTS.Shared.DTOs
{
    public class TrainerDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("skill")]
        public string Skill { get; set; } = string.Empty;
        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;
    }
}
