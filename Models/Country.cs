using System.Text.Json.Serialization;
using System.Text.Json;

namespace AtlasFlow.Models
{
    public class Country {

        //cca2 looking for Country Code in Json
        [JsonPropertyName("cca2")]
        public String Code { get; set; } = string.Empty;

        //name looking for Country Name in Json
        [JsonPropertyName("name")]
        public String Name { get; set; } = string.Empty;

        //capital looking for Country Capital in Json
        [JsonPropertyName("capital")]
        public String Capital { get; set; } = string.Empty;

        //region looking for Country Region in Json
        [JsonPropertyName("region")]
        public String Region { get; set; } = string.Empty;

        //subregion looking for Country Subregion in Json
        [JsonPropertyName("subregion")]
        public String Subregion { get; set; } = string.Empty;

        //population looking for Country Population in Json
        [JsonPropertyName("population")]
        public long Population { get; set; }

        //latlng looking for Country Latitude and Longitude in Json
        [JsonPropertyName("latlng")]
        public double[]? LatLng { get; set; }

        //flag looking for Country Flag in Json
        [JsonPropertyName("flag")]
        public String Flag { get; set; } = string.Empty;

        //stores any extra data that Json file have
        public Dictionary<String, JsonElement>? AdditionalData { get; set; }

        //returns latitude safely if it has at least 2 numbers if no we set it to 0
        public double Latitude => LatLng is { Length: >= 2 } ? LatLng[0] : 0.0;

        //returns longitude safely if it has at least 2 numbers if no we also set it to 0
        public double Longitude => LatLng is { Length: >= 2 } ? LatLng[1] : 0.0;

    }
}