using System;
using System.IO;

namespace NinoMusicServer.Utils
{
    public static class DbConstants
    {
        private static string? _databasePath;

        public static string DatabasePath
        {
            get
            {
                if (string.IsNullOrEmpty(_databasePath))
                {
                    string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                    string ninoMusicPath = Path.Combine(appDataPath, "NinoMusicServer");
                    
                    if (!Directory.Exists(ninoMusicPath))
                    {
                        Directory.CreateDirectory(ninoMusicPath);
                    }
                    
                    _databasePath = Path.Combine(ninoMusicPath, "musicserver.db");
                }
                return _databasePath;
            }
        }

        public const string CreateTableMusics = @"
            CREATE TABLE IF NOT EXISTS musics (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                artist TEXT,
                album TEXT,
                year TEXT,
                track INTEGER,
                musicTitle TEXT,
                genre TEXT,
                duration INTEGER,
                filePath TEXT UNIQUE,
                hasLyric INTEGER
            )";
    }
}
