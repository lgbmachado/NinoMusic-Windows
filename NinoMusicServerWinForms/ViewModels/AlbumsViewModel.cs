using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using NinoMusicServer.Models;
using NinoMusicServer.Utils;

namespace NinoMusicServer.ViewModels
{
    public class AlbumsViewModel
    {
        public event EventHandler? AlbumsChanged;
        
        private SqliteConnection? _database;
        private List<Album> _albums = new List<Album>();

        public List<Album> Albums => _albums;

        public AlbumsViewModel()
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

        public void ReloadAlbums()
        {
            _albums.Clear();
            
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    SELECT DISTINCT album, artist, year, genre 
                    FROM musics 
                    WHERE album != '' 
                    ORDER BY artist, year, album";
                
                using var reader = command.ExecuteReader();
                int seq = 1;
                
                while (reader.Read())
                {
                    var album = new Album
                    {
                        Seq = seq++,
                        AlbumName = reader.GetString(0),
                        Artist = reader.GetString(1),
                        Year = reader.GetString(2),
                        Genre = reader.GetString(3)
                    };

                    album.Musics = GetAlbumMusics(album.AlbumName, album.Artist);
                    _albums.Add(album);
                }
                
                AlbumsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar álbuns: {ex.Message}");
            }
        }

        private List<AlbumMusic> GetAlbumMusics(string albumName, string artist)
        {
            var musics = new List<AlbumMusic>();
            
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    SELECT id, track, musicTitle, duration, filePath 
                    FROM musics 
                    WHERE album = @album AND artist = @artist 
                    ORDER BY track";
                
                command.Parameters.AddWithValue("@album", albumName);
                command.Parameters.AddWithValue("@artist", artist);
                
                using var reader = command.ExecuteReader();
                int seq = 1;
                
                while (reader.Read())
                {
                    musics.Add(new AlbumMusic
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
                Console.WriteLine($"Erro ao carregar músicas do álbum: {ex.Message}");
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
