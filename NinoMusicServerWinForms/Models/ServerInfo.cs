using System.Text.Json.Serialization;

namespace NinoMusicServer.Models
{
    public class ServerInfo
    {
        [JsonPropertyName("server_name")]
        public string? ServerName { get; set; }

        [JsonPropertyName("music_count")]
        public int? MusicCount { get; set; }

        [JsonPropertyName("last_update")]
        public string? LastUpdate { get; set; }
    }
}
