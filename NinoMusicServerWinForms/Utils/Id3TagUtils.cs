using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using TagLib;

namespace NinoMusicServer.Utils
{
    public static class Id3TagUtils
    {
        public static Image? GetImageCover(string path)
        {
            try
            {
                using var file = TagLib.File.Create(path);
                var pictures = file.Tag.Pictures;
                
                if (pictures != null && pictures.Length > 0)
                {
                    var bin = pictures[0].Data.Data;
                    using var ms = new MemoryStream(bin);
                    return Image.FromStream(ms);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter capa: {ex.Message}");
            }
            
            return null;
        }

        public static string? GetLyrics(string path)
        {
            try
            {
                using var file = TagLib.File.Create(path);
                return file.Tag.Lyrics;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao obter letra: {ex.Message}");
                return null;
            }
        }

        public static void SetLyrics(string path, string lyrics)
        {
            try
            {
                using var file = TagLib.File.Create(path);
                file.Tag.Lyrics = lyrics;
                file.Save();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar letra: {ex.Message}");
            }
        }

        public static (string artist, string album, string title, string year, uint track, string genre, int duration) GetMusicInfo(string path)
        {
            try
            {
                using var file = TagLib.File.Create(path);
                var tag = file.Tag;
                var properties = file.Properties;

                return (
                    tag.FirstPerformer ?? "Unknown Artist",
                    tag.Album ?? "Unknown Album",
                    tag.Title ?? Path.GetFileNameWithoutExtension(path),
                    tag.Year.ToString() ?? "0",
                    tag.Track,
                    tag.FirstGenre ?? "Unknown",
                    (int)properties.Duration.TotalSeconds
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao ler tags: {ex.Message}");
                return ("Unknown Artist", "Unknown Album", Path.GetFileNameWithoutExtension(path), "0", 0, "Unknown", 0);
            }
        }

        public static void UpdateTags(string path, string artist, string album, string title, string year, uint track, string genre)
        {
            try
            {
                using var file = TagLib.File.Create(path);
                file.Tag.Performers = new[] { artist };
                file.Tag.Album = album;
                file.Tag.Title = title;
                
                if (uint.TryParse(year, out uint yearValue))
                {
                    file.Tag.Year = yearValue;
                }
                
                file.Tag.Track = track;
                file.Tag.Genres = new[] { genre };
                file.Save();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao atualizar tags: {ex.Message}");
            }
        }

        public static byte[]? GetCoverAsJpeg(string path)
        {
            try
            {
                var image = GetImageCover(path);
                if (image != null)
                {
                    using var ms = new MemoryStream();
                    image.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao converter capa: {ex.Message}");
            }
            
            return null;
        }
    }
}
