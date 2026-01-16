using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using NinoMusicServer.Models;
using NinoMusicServer.Utils;

namespace NinoMusicServer.ViewModels
{
    public class ArtistsViewModel
    {
        public event EventHandler? ArtistsChanged;
        
        private SqliteConnection? _database;
        private List<Artist> _artists = new List<Artist>();

        public List<Artist> Artists => _artists;

        public ArtistsViewModel()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                _database = new SqliteConnection($"Data Source={DbConstants.DatabasePath}");
                _database.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inicializar banco de dados: {ex.Message}");
            }
        }

        public void ReloadArtists()
        {
            _artists.Clear();
            
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    SELECT DISTINCT artist, genre 
                    FROM musics 
                    WHERE artist != '' 
                    ORDER BY artist";
                
                using var reader = command.ExecuteReader();
                int seq = 1;
                
                while (reader.Read())
                {
                    var artist = new Artist
                    {
                        Seq = seq++,
                        ArtistName = reader.GetString(0),
                        Genre = reader.GetString(1)
                    };

                    artist.Albums = GetArtistAlbums(artist.ArtistName);
                    _artists.Add(artist);
                }
                
                ArtistsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar artistas: {ex.Message}");
            }
        }

        private List<ArtistAlbum> GetArtistAlbums(string artistName)
        {
            var albums = new List<ArtistAlbum>();
            
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    SELECT DISTINCT album, year 
                    FROM musics 
                    WHERE artist = @artist AND album != '' 
                    ORDER BY year, album";
                
                command.Parameters.AddWithValue("@artist", artistName);
                
                using var reader = command.ExecuteReader();
                int seq = 1;
                
                while (reader.Read())
                {
                    var album = new ArtistAlbum
                    {
                        Seq = seq++,
                        Album = reader.GetString(0),
                        Year = reader.GetString(1)
                    };

                    album.Musics = GetArtistAlbumMusics(artistName, album.Album);
                    albums.Add(album);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar álbuns do artista: {ex.Message}");
            }
            
            return albums;
        }

        private List<ArtistMusic> GetArtistAlbumMusics(string artistName, string albumName)
        {
            var musics = new List<ArtistMusic>();
            
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    SELECT id, track, musicTitle, duration, filePath 
                    FROM musics 
                    WHERE artist = @artist AND album = @album 
                    ORDER BY track";
                
                command.Parameters.AddWithValue("@artist", artistName);
                command.Parameters.AddWithValue("@album", albumName);
                
                using var reader = command.ExecuteReader();
                int seq = 1;
                
                while (reader.Read())
                {
                    musics.Add(new ArtistMusic
                    {
                        Seq = seq++,
                        IdServer = reader.GetInt32(0),
                        Track = reader.GetInt32(1),
                        MusicTitle = reader.GetString(2),
                        Duration = reader.GetInt32(3),
                        FilePath = reader.GetString(4)
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar músicas: {ex.Message}");
            }
            
            return musics;
        }

        public void Dispose()
        {
            _database?.Close();
            _database?.Dispose();
        }
    }
}
