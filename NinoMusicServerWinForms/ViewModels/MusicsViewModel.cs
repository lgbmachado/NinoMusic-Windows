using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using NinoMusicServer.Models;
using NinoMusicServer.Utils;

namespace NinoMusicServer.ViewModels
{
    public class MusicsViewModel
    {
        public event EventHandler? MusicsChanged;
        
        private SqliteConnection? _database;
        private List<Music> _musics = new List<Music>();

        public List<Music> Musics => _musics;

        public MusicsViewModel()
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

        public void ReloadMusics()
        {
            _musics.Clear();
            
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = "SELECT * FROM musics ORDER BY artist, album, track";
                
                using var reader = command.ExecuteReader();
                int seq = 1;
                
                while (reader.Read())
                {
                    _musics.Add(new Music
                    {
                        Seq = seq++,
                        IdServer = reader.GetInt32(0),
                        Artist = reader.GetString(1),
                        Album = reader.GetString(2),
                        Year = reader.GetString(3),
                        Track = reader.GetInt32(4),
                        MusicTitle = reader.GetString(5),
                        Genre = reader.GetString(6),
                        Duration = reader.GetInt32(7),
                        FilePath = reader.GetString(8),
                        HasLyric = reader.GetInt32(9) == 1
                    });
                }
                
                MusicsChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar músicas: {ex.Message}");
            }
        }

        public void AddMusic(Music music)
        {
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    INSERT INTO musics (artist, album, year, track, musicTitle, genre, duration, filePath, hasLyric)
                    VALUES (@artist, @album, @year, @track, @title, @genre, @duration, @path, @hasLyric)";
                
                command.Parameters.AddWithValue("@artist", music.Artist);
                command.Parameters.AddWithValue("@album", music.Album);
                command.Parameters.AddWithValue("@year", music.Year);
                command.Parameters.AddWithValue("@track", music.Track);
                command.Parameters.AddWithValue("@title", music.MusicTitle);
                command.Parameters.AddWithValue("@genre", music.Genre);
                command.Parameters.AddWithValue("@duration", music.Duration);
                command.Parameters.AddWithValue("@path", music.FilePath);
                command.Parameters.AddWithValue("@hasLyric", music.HasLyric ? 1 : 0);
                
                command.ExecuteNonQuery();
                ReloadMusics();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao adicionar música: {ex.Message}");
            }
        }

        public void UpdateMusic(Music music)
        {
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    UPDATE musics 
                    SET artist = @artist, album = @album, year = @year, track = @track, 
                        musicTitle = @title, genre = @genre, hasLyric = @hasLyric
                    WHERE id = @id";
                
                command.Parameters.AddWithValue("@artist", music.Artist);
                command.Parameters.AddWithValue("@album", music.Album);
                command.Parameters.AddWithValue("@year", music.Year);
                command.Parameters.AddWithValue("@track", music.Track);
                command.Parameters.AddWithValue("@title", music.MusicTitle);
                command.Parameters.AddWithValue("@genre", music.Genre);
                command.Parameters.AddWithValue("@hasLyric", music.HasLyric ? 1 : 0);
                command.Parameters.AddWithValue("@id", music.IdServer);
                
                command.ExecuteNonQuery();
                ReloadMusics();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao atualizar música: {ex.Message}");
            }
        }

        public void DeleteMusic(int id)
        {
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = "DELETE FROM musics WHERE id = @id";
                command.Parameters.AddWithValue("@id", id);
                
                command.ExecuteNonQuery();
                ReloadMusics();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao deletar música: {ex.Message}");
            }
        }

        public List<Music> SearchMusics(string searchText)
        {
            return _musics.Where(m =>
                m.Artist.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                m.Album.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                m.MusicTitle.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                m.Genre.Contains(searchText, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public void Dispose()
        {
            _database?.Close();
            _database?.Dispose();
        }
    }
}
