using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using NinoMusicServer.Models;
using NinoMusicServer.Utils;

namespace NinoMusicServer.ViewModels
{
    public class LibraryViewModel
    {
        public event EventHandler? LibraryChanged;
        public event EventHandler<string>? StatusChanged;

        private SqliteConnection? _database;
        private string _currentDirectory = string.Empty;

        public LibraryViewModel()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                _database = new SqliteConnection($"Data Source={DbConstants.DatabasePath}");
                _database.Open();
                
                using var command = _database.CreateCommand();
                command.CommandText = DbConstants.CreateTableMusics;
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao inicializar banco de dados: {ex.Message}");
            }
        }

        public void ScanDirectory(string directory)
        {
            _currentDirectory = directory;
            StatusChanged?.Invoke(this, "Escaneando diretório...");
            
            try
            {
                var musicFiles = Directory.GetFiles(directory, "*.mp3", SearchOption.AllDirectories)
                    .Concat(Directory.GetFiles(directory, "*.m4a", SearchOption.AllDirectories))
                    .ToList();

                int count = 0;
                int total = musicFiles.Count;

                foreach (var file in musicFiles)
                {
                    count++;
                    StatusChanged?.Invoke(this, $"Processando {count}/{total}: {Path.GetFileName(file)}");
                    
                    if (!MusicExists(file))
                    {
                        AddMusicFromFile(file);
                    }
                }

                StatusChanged?.Invoke(this, $"Escaneamento concluído! {count} arquivos processados.");
                LibraryChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                StatusChanged?.Invoke(this, $"Erro: {ex.Message}");
            }
        }

        private bool MusicExists(string filePath)
        {
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM musics WHERE filePath = @path";
                command.Parameters.AddWithValue("@path", filePath);
                
                var result = command.ExecuteScalar();
                return Convert.ToInt32(result) > 0;
            }
            catch
            {
                return false;
            }
        }

        private void AddMusicFromFile(string filePath)
        {
            try
            {
                var (artist, album, title, year, track, genre, duration) = Id3TagUtils.GetMusicInfo(filePath);
                var hasLyric = !string.IsNullOrEmpty(Id3TagUtils.GetLyrics(filePath));

                using var command = _database!.CreateCommand();
                command.CommandText = @"
                    INSERT OR IGNORE INTO musics (artist, album, year, track, musicTitle, genre, duration, filePath, hasLyric)
                    VALUES (@artist, @album, @year, @track, @title, @genre, @duration, @path, @hasLyric)";
                
                command.Parameters.AddWithValue("@artist", artist);
                command.Parameters.AddWithValue("@album", album);
                command.Parameters.AddWithValue("@year", year);
                command.Parameters.AddWithValue("@track", (int)track);
                command.Parameters.AddWithValue("@title", title);
                command.Parameters.AddWithValue("@genre", genre);
                command.Parameters.AddWithValue("@duration", duration);
                command.Parameters.AddWithValue("@path", filePath);
                command.Parameters.AddWithValue("@hasLyric", hasLyric ? 1 : 0);
                
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao adicionar música {filePath}: {ex.Message}");
            }
        }

        public void ClearLibrary()
        {
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = "DELETE FROM musics";
                command.ExecuteNonQuery();
                
                LibraryChanged?.Invoke(this, EventArgs.Empty);
                StatusChanged?.Invoke(this, "Biblioteca limpa!");
            }
            catch (Exception ex)
            {
                StatusChanged?.Invoke(this, $"Erro ao limpar biblioteca: {ex.Message}");
            }
        }

        public int GetMusicCount()
        {
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = "SELECT COUNT(*) FROM musics";
                var result = command.ExecuteScalar();
                return Convert.ToInt32(result);
            }
            catch
            {
                return 0;
            }
        }

        public void Dispose()
        {
            _database?.Close();
            _database?.Dispose();
        }
    }
}
