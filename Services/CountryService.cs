using System.Text.Json;
using AtlasFlow.Models;

namespace AtlasFlow.Services
{
    public class CountryService
    {
        //online Json Source
        private const String RemoteUrl = "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";

        //Local fallback Json File inside Resources/Raw
        private const String BundledFileName = "countries-2026.json";

        //HttpClient injected with dependency in MauiProgram.cs
        private readonly HttpClient _httpClient;

        //In-memory cache so we don`t parse Json file again and again when the page is opening
        private List<Country>? _cache;

        //allows Json property names to match with ignore of the letters case upper or lower
        private static readonly JsonSerializerOptions JsonOptions = new() {
            PropertyNameCaseInsensitive = true
        };

        public CountryService(HttpClient httpClient) {

            _httpClient = httpClient;

        }

        //Returns the list of countries from cache or internet or local file
        public async Task<IReadOnlyList<Country>> GetCountriesAsync(bool forceRefresh = false) {

            //returns cached countries immediately unless a refresh was requested
            if (!forceRefresh && _cache is not null) return _cache;

            //try donwloading fresh data first if it offline or failed we are refered to local file
            string? json = await TryFetchRemoteJsonAsync() ?? await TryLoadBundledJsonAsync();

            if (string.IsNullOrWhiteSpace(json)) return [];

            //Convert Json information to C# Country objects and sorts it in alphabetic way
            var parsed = JsonSerializer.Deserialize<List<Country>>(json, JsonOptions) ?? [];
            _cache = parsed
                .Where(c => !string.IsNullOrWhiteSpace(c.Name))
                .OrderBy(c => c.Name)
                .ToList();
            return _cache;

        }

        //trying to acces json in the web with 8-second timeout
        private async Task<String?> TryFetchRemoteJsonAsync() {

            if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet) return null;

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(8));
                return await _httpClient.GetStringAsync(RemoteUrl, cts.Token);
            }
            catch { return null;  }
        }

        //reads the local json file which is in the app
        private static async Task<string?> TryLoadBundledJsonAsync() {

            try
            {
                await using var stream = await FileSystem.OpenAppPackageFileAsync(BundledFileName);
                using var reader = new StreamReader(stream);
                return await reader.ReadToEndAsync();
            }
            catch { return null; }

        }

    }
}
