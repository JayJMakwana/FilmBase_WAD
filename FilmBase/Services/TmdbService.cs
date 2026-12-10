using System.Text.Json;
using System.Text.Json.Serialization;
using FilmBase.Models.DTOs;

namespace FilmBase.Services
{
    public class TmdbSearchResponse
    {
        [JsonPropertyName("results")]
        public List<TmdbMovieDto> Results { get; set; } = new List<TmdbMovieDto>();
    }

    public class TmdbService : IMovieApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _workerUrl = "https://filmbase-asp.jaym15993.workers.dev";

        public TmdbService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<TmdbMovieDto>> SearchMoviesAsync(string query, int page = 1)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<TmdbMovieDto>();

            var response = await _httpClient.GetAsync($"{_workerUrl}/search/multi?query={Uri.EscapeDataString(query)}&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, options);

            return data?.Results?.Where(r => r.MediaType == "movie" || r.MediaType == "tv") ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetTrendingMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/trending/movie/week?page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetTopRatedMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/movie/top_rated?page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetPopularSeriesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/tv/popular?page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            var results = data?.Results ?? new List<TmdbMovieDto>();

            foreach (var show in results)
            {
                show.MediaType = "tv";
            }

            return results;
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetNewReleasedMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/movie/now_playing?page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetOscarsWinningMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?sort_by=vote_average.desc&vote_count.gte=10000&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetEnglishMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?with_original_language=en&sort_by=popularity.desc&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetHindiMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?with_original_language=hi&sort_by=popularity.desc&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<TmdbMovieDto> GetMovieDetailsAsync(int id, string mediaType = "movie")
        {
            var type = mediaType?.ToLower() == "tv" ? "tv" : "movie";
            var response = await _httpClient.GetAsync($"{_workerUrl}/{type}/{id}?append_to_response=credits");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var item = JsonSerializer.Deserialize<TmdbMovieDto>(jsonString, options) ?? new TmdbMovieDto();
            item.MediaType = type;
            return item;
        }

        public async Task<IEnumerable<TmdbMovieDto>> DiscoverMoviesAsync(string filterType, string filterValue, int page = 1)
        {
            string endpoint = $"/discover/movie?page={page}&include_adult=true&";

            if (filterType == "year")
                endpoint += $"primary_release_year={filterValue}";
            else if (filterType == "language")
                endpoint += $"with_original_language={filterValue}";
            else if (filterType == "genre")
                endpoint += $"with_genres={filterValue}";

            var response = await _httpClient.GetAsync($"{_workerUrl}{endpoint}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetAnimationMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?with_genres=16&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetHorrorMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?with_genres=27&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetSciFiMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?with_genres=878&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetGujaratiMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?with_original_language=gu&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }

        public async Task<IEnumerable<TmdbMovieDto>> GetSouthIndianMoviesAsync(int page = 1)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/discover/movie?with_original_language=ta|te|ml|kn&sort_by=popularity.desc&include_adult=true&page={page}");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return data?.Results ?? new List<TmdbMovieDto>();
        }
        public async Task<List<TmdbPersonDto>> SearchActorsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<TmdbPersonDto>();

            var response = await _httpClient.GetAsync($"{_workerUrl}/search/person?query={Uri.EscapeDataString(query)}&include_adult=true");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbPersonSearchResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return data?.Results?
                .OrderByDescending(p => p.Popularity)
                .ToList() ?? new List<TmdbPersonDto>();
        }

        public async Task<List<TmdbMovieDto>> GetActorCreditsAsync(int personId)
        {
            var response = await _httpClient.GetAsync($"{_workerUrl}/person/{personId}/combined_credits");
            response.EnsureSuccessStatusCode();
            var jsonString = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<TmdbCombinedCreditsResponse>(jsonString, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (data?.Cast == null)
                return new List<TmdbMovieDto>();

            return data.Cast
                .Where(c => (c.MediaType == "movie" || c.MediaType == "tv") && !string.IsNullOrEmpty(c.PosterPath))
                .GroupBy(c => new { c.Id, c.MediaType })
                .Select(g => g.First())
                .OrderByDescending(c => c.VoteAverage)
                .ToList();
        }
    }
}