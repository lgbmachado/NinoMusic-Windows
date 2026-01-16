using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EmbedIO;
using EmbedIO.Actions;
using EmbedIO.Files;
using Microsoft.Data.Sqlite;
using NinoMusicServer.Models;
using NinoMusicServer.Utils;

namespace NinoMusicServer.ViewModels
{
    public enum ServerCommand
    {
        PlayMusic,
        ListMusic,
        GetCover,
        GetLyric,
        ServerInfo
    }

    public class ServerViewModel
    {
        public event EventHandler<ServerLog>? LogAdded;
        public event EventHandler<bool>? ServerStatusChanged;

        private WebServer? _webServer;
        private const int ServerPort = 8080;
        private SqliteConnection? _database;
        private bool _isRunning = false;

        public bool IsRunning => _isRunning;

        public ServerViewModel()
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
                AddLog(ServerLogType.Error, $"Erro ao inicializar banco de dados: {ex.Message}");
            }
        }

        public void StartMusicServer()
        {
            try
            {
                _webServer = new WebServer(o => o
                    .WithUrlPrefix($"http://*:{ServerPort}/")
                    .WithMode(HttpListenerMode.EmbedIO))
                    .WithModule(new ActionModule("/", HttpVerbs.Get, ProcessRequest));

                _webServer.RunAsync();
                _isRunning = true;
                ServerStatusChanged?.Invoke(this, true);
                AddLog(ServerLogType.Info, "Servidor inicializado com sucesso!");
            }
            catch (Exception ex)
            {
                AddLog(ServerLogType.Error, $"Erro ao iniciar servidor: {ex.Message}");
                _isRunning = false;
                ServerStatusChanged?.Invoke(this, false);
            }
        }

        public void StopServer()
        {
            try
            {
                _webServer?.Dispose();
                _webServer = null;
                _isRunning = false;
                ServerStatusChanged?.Invoke(this, false);
                AddLog(ServerLogType.Info, "Servidor finalizado com sucesso!");
            }
            catch (Exception ex)
            {
                AddLog(ServerLogType.Error, $"Erro ao parar servidor: {ex.Message}");
            }
        }

        private async Task ProcessRequest(IHttpContext context)
        {
            var path = context.Request.Url.AbsolutePath;
            var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                context.Response.StatusCode = 400;
                await context.SendStringAsync("ERRO: COMANDO INVÁLIDO", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, "Solicitado comando inválido!");
                return;
            }

            var command = parts[0].ToLower();

            switch (command)
            {
                case "playmusic":
                    await PlayMusic(context, parts);
                    break;
                case "listmusic":
                    await ListMusic(context);
                    break;
                case "getcover":
                    await GetCover(context, parts);
                    break;
                case "getlyric":
                    await GetLyric(context, parts);
                    break;
                case "serverinfo":
                    await GetServerInfo(context);
                    break;
                default:
                    context.Response.StatusCode = 400;
                    await context.SendStringAsync($"ERRO: COMANDO INVÁLIDO: {command}", "text/html", Encoding.UTF8);
                    AddLog(ServerLogType.Error, $"Comando inválido: {command}");
                    break;
            }
        }

        private async Task PlayMusic(IHttpContext context, string[] parts)
        {
            if (parts.Length < 2)
            {
                context.Response.StatusCode = 400;
                await context.SendStringAsync("ERRO: FALTA PARÂMETRO", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, "Solicitação sem parâmetro!");
                return;
            }

            if (!int.TryParse(parts[1], out int musicId))
            {
                context.Response.StatusCode = 400;
                await context.SendStringAsync("ERRO: PARÂMETRO INVÁLIDO", "text/html", Encoding.UTF8);
                return;
            }

            var filePath = GetMusicPathById(musicId);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                context.Response.StatusCode = 404;
                await context.SendStringAsync("ERRO: ARQUIVO NÃO ENCONTRADO", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, $"Arquivo não encontrado para ID {musicId}!");
                return;
            }

            try
            {
                var fileData = await System.IO.File.ReadAllBytesAsync(filePath);
                context.Response.ContentType = "audio/mpeg";
                await context.Response.OutputStream.WriteAsync(fileData, 0, fileData.Length);
                AddLog(ServerLogType.Info, $"Enviada música do arquivo \"{Path.GetFileName(filePath)}\"!");
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                await context.SendStringAsync($"ERRO: {ex.Message}", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, $"Falha ao ler arquivo: {ex.Message}");
            }
        }

        private async Task ListMusic(IHttpContext context)
        {
            var musicsList = GetAllMusics();
            var json = JsonSerializer.Serialize(musicsList);
            
            context.Response.ContentType = "application/json";
            await context.SendStringAsync(json, "application/json", Encoding.UTF8);
            AddLog(ServerLogType.Info, "Enviada lista de músicas.");
        }

        private async Task GetCover(IHttpContext context, string[] parts)
        {
            if (parts.Length < 2)
            {
                context.Response.StatusCode = 400;
                await context.SendStringAsync("ERRO: FALTA PARÂMETRO", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, "Solicitação sem parâmetro!");
                return;
            }

            if (!int.TryParse(parts[1], out int musicId))
            {
                context.Response.StatusCode = 400;
                await context.SendStringAsync("ERRO: PARÂMETRO INVÁLIDO", "text/html", Encoding.UTF8);
                return;
            }

            var filePath = GetMusicPathById(musicId);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                context.Response.StatusCode = 404;
                await context.SendStringAsync("ERRO: ARQUIVO NÃO ENCONTRADO", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, $"Arquivo não encontrado para ID {musicId}!");
                return;
            }

            try
            {
                var coverData = Id3TagUtils.GetCoverAsJpeg(filePath);
                if (coverData != null)
                {
                    context.Response.ContentType = "image/jpeg";
                    await context.Response.OutputStream.WriteAsync(coverData, 0, coverData.Length);
                    AddLog(ServerLogType.Info, "Enviada capa do álbum.");
                }
                else
                {
                    context.Response.StatusCode = 404;
                    await context.SendStringAsync("ERRO: CAPA NÃO ENCONTRADA", "text/html", Encoding.UTF8);
                    AddLog(ServerLogType.Error, "Capa não encontrada!");
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                await context.SendStringAsync($"ERRO: {ex.Message}", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, $"Falha ao obter capa: {ex.Message}");
            }
        }

        private async Task GetLyric(IHttpContext context, string[] parts)
        {
            if (parts.Length < 2)
            {
                context.Response.StatusCode = 400;
                await context.SendStringAsync("ERRO: FALTA PARÂMETRO", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, "Solicitação sem parâmetro!");
                return;
            }

            if (!int.TryParse(parts[1], out int musicId))
            {
                context.Response.StatusCode = 400;
                await context.SendStringAsync("ERRO: PARÂMETRO INVÁLIDO", "text/html", Encoding.UTF8);
                return;
            }

            var filePath = GetMusicPathById(musicId);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            {
                context.Response.StatusCode = 404;
                await context.SendStringAsync("ERRO: ARQUIVO NÃO ENCONTRADO", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, $"Arquivo não encontrado para ID {musicId}!");
                return;
            }

            try
            {
                var lyrics = Id3TagUtils.GetLyrics(filePath);
                if (!string.IsNullOrEmpty(lyrics))
                {
                    context.Response.ContentType = "text/plain";
                    await context.SendStringAsync(lyrics, "text/plain", Encoding.UTF8);
                    AddLog(ServerLogType.Info, "Enviada letra da música.");
                }
                else
                {
                    context.Response.StatusCode = 404;
                    await context.SendStringAsync("ERRO: LETRA NÃO ENCONTRADA", "text/html", Encoding.UTF8);
                    AddLog(ServerLogType.Error, "Letra não encontrada!");
                }
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = 500;
                await context.SendStringAsync($"ERRO: {ex.Message}", "text/html", Encoding.UTF8);
                AddLog(ServerLogType.Error, $"Falha ao obter letra: {ex.Message}");
            }
        }

        private async Task GetServerInfo(IHttpContext context)
        {
            var info = new ServerInfo
            {
                ServerName = "Nino Music Server",
                MusicCount = GetMusicCount(),
                LastUpdate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var json = JsonSerializer.Serialize(info);
            context.Response.ContentType = "application/json";
            await context.SendStringAsync(json, "application/json", Encoding.UTF8);
            AddLog(ServerLogType.Info, "Enviadas informações do servidor.");
        }

        private string? GetMusicPathById(int id)
        {
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = "SELECT filePath FROM musics WHERE id = @id";
                command.Parameters.AddWithValue("@id", id);
                
                var result = command.ExecuteScalar();
                return result?.ToString();
            }
            catch (Exception ex)
            {
                AddLog(ServerLogType.Error, $"Erro ao buscar música: {ex.Message}");
                return null;
            }
        }

        private List<Music> GetAllMusics()
        {
            var musics = new List<Music>();
            
            try
            {
                using var command = _database!.CreateCommand();
                command.CommandText = "SELECT * FROM musics ORDER BY artist, album, track";
                
                using var reader = command.ExecuteReader();
                int seq = 1;
                
                while (reader.Read())
                {
                    musics.Add(new Music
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
            }
            catch (Exception ex)
            {
                AddLog(ServerLogType.Error, $"Erro ao listar músicas: {ex.Message}");
            }
            
            return musics;
        }

        private int GetMusicCount()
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

        private void AddLog(ServerLogType type, string description)
        {
            var log = new ServerLog(DateTime.Now, type, description);
            LogAdded?.Invoke(this, log);
        }

        public void Dispose()
        {
            StopServer();
            _database?.Close();
            _database?.Dispose();
        }
    }
}
