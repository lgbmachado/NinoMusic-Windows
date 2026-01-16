using System;
using System.Text.Json.Serialization;

namespace NinoMusicServer.Models
{
    public class Music
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonPropertyName("seq")]
        public int Seq { get; set; }

        [JsonPropertyName("idServer")]
        public int IdServer { get; set; }

        [JsonPropertyName("artist")]
        public string Artist { get; set; } = string.Empty;

        [JsonPropertyName("album")]
        public string Album { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        public string Year { get; set; } = string.Empty;

        [JsonPropertyName("track")]
        public int Track { get; set; }

        [JsonPropertyName("musicTitle")]
        public string MusicTitle { get; set; } = string.Empty;

        [JsonPropertyName("genre")]
        public string Genre { get; set; } = string.Empty;

        [JsonPropertyName("duration")]
        public int Duration { get; set; }

        [JsonPropertyName("filePath")]
        public string FilePath { get; set; } = string.Empty;

        [JsonPropertyName("hasLyric")]
        public bool HasLyric { get; set; }

        public static Music Empty => new Music
        {
            Seq = 0,
            IdServer = 0,
            Artist = string.Empty,
            Album = string.Empty,
            Year = string.Empty,
            Track = 0,
            MusicTitle = string.Empty,
            Genre = string.Empty,
            Duration = 0,
            FilePath = string.Empty,
            HasLyric = false
        };
    }
}
