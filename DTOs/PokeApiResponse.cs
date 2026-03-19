using System.Text.Json.Serialization;

namespace CSPokeBola.DTOs 
{
    public class PokeApiResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("sprites")]
        public SpriteData Sprites { get; set; }

        [JsonPropertyName("types")]
        public List<TypeEntry> Types { get; set; }
    }

    public class SpriteData
    {
        [JsonPropertyName("front_default")]
        public string FrontDefault { get; set; }
    }

    public class TypeEntry
    {
        [JsonPropertyName("type")]
        public TypeDetail Type { get; set; }
    }

    public class TypeDetail
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}