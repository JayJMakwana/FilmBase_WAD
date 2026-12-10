using System.Text.Json.Serialization;

namespace FilmBase.Models.DTOs
{
    public class TmdbPersonSearchResponse
    {
        [JsonPropertyName("results")]
        public List<TmdbPersonDto> Results { get; set; } = new();
    }

    public class TmdbPersonDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("profile_path")]
        public string? ProfilePath { get; set; }

        [JsonPropertyName("known_for_department")]
        public string? KnownForDepartment { get; set; }

        [JsonPropertyName("popularity")]
        public double Popularity { get; set; }
    }

    public class TmdbCombinedCreditsResponse
    {
        [JsonPropertyName("cast")]
        public List<TmdbMovieDto> Cast { get; set; } = new();
    }
}