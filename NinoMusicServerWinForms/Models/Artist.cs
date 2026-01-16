using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace NinoMusicServer.Models
{
    public class Artist
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonPropertyName("seq")]
        public int Seq { get; set; }

        [JsonPropertyName("artist")]
        public string ArtistName { get; set; } = string.Empty;

        [JsonPropertyName("genre")]
        public string Genre { get; set; } = string.Empty;

        [JsonPropertyName("albuns")]
        public List<ArtistAlbum> Albums { get; set; } = new List<ArtistAlbum>();

        public static Artist Empty => new Artist
        {
            Seq = 0,
            ArtistName = string.Empty,
            Genre = string.Empty,
            Albums = new List<ArtistAlbum>()
        };
    }

    public class ArtistAlbum
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [JsonPropertyName("seq")]
        public int Seq { get; set; }

        [JsonPropertyName("album")]
        public string Album { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        public string Year { get; set; } = string.Empty;

        [JsonPropertyName("musics")]
        public List<ArtistMusic> Musics { get; set; } = new List<ArtistMusic>();

        public static ArtistAlbum Empty => new ArtistAlbum
        {
            Seq = 0,
            Album = string.Empty,
            Year = string.Empty,
            Musics = new List<ArtistMusic>()
        };
    }

    public class ArtistMusic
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
