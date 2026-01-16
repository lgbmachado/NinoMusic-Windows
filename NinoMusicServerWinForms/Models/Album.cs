using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NinoMusicServer.Models
{
    public class Album
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonPropertyName("seq")]
        public int Seq { get; set; }

        [JsonPropertyName("album")]
        public string AlbumName { get; set; } = string.Empty;

        [JsonPropertyName("artist")]
        public string Artist { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        public string Year { get; set; } = string.Empty;

        [JsonPropertyName("genre")]
        public string Genre { get; set; } = string.Empty;

        [JsonPropertyName("musics")]
        public List<AlbumMusic> Musics { get; set; } = new List<AlbumMusic>();

        public static Album Empty => new Album
        {
            Seq = 0,
            AlbumName = string.Empty,
            Artist = string.Empty,
            Year = string.Empty,
            Genre = string.Empty,
            Musics = new List<AlbumMusic>()
        };
    }

    public class AlbumMusic
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonPropertyName("seq")]
        public int Seq { get; set; }

        [JsonPropertyName("idServer")]
        public int IdServer { get; set; }

        [JsonPropertyName("track")]
        public int Track { get; set; }

        [JsonPropertyName("musicTitle")]
        public string MusicTitle { get; set; } = string.Empty;

        [JsonPropertyName("duration")]
        public int Duration { get; set; }

        [JsonPropertyName("filePath")]
        public string FilePath { get; set; } = string.Empty;
    }
}
