using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SQLite;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;
using NinoMusicServer.Models;

namespace NinoMusicServer.Services
{
    internal class Database
    {
        private static readonly string databasePath = String.Format("Uri = File:{0}{1}", AppDomain.CurrentDomain.BaseDirectory, "MuiscDatabase.db");
        private SQLiteConnection database;

        private const string colRowId = "RowId";

        private const string tableDirectories = "Directories";
        private const string colDirName = "Name";
        private const string colDirPath = "DirPath";

        private const string tableMusics = "Musics";
        private const string colFilePath = "FilePath";
        private const string colIdArtist = "IdArtist";
        private const string colDuration = "Duration";
        private const string colTrack = "Track";
        private const string colIdAlbum = "IdAlbum";
        private const string colTitle = "Title";
        private const string colIdGenre = "IdGenre";

        private const string tableArtists = "Artists";
        private const string colArtist = "Artist";

        private const string tableAlbuns = "Albuns";
        private const string colAlbum = "Album";
        private const string colYear = "Year";

        private const string tableGenres = "Genres";
        private const string colGenre = "Genre";

        public Database()
        {
            Console.WriteLine(String.Format("Path banco de dados: {0}", databasePath));
            database = new SQLiteConnection(databasePath);
            database.Open();
            this.CreateTables();
        }

        internal void CleanMusicsTable()
        {
            if (!DeleteRowsTableAlbuns())
            {

            }

            if (!DeleteRowsTableGenres())
            {

            }

            if (!DeleteRowsTableArtists())
            {

            }

            if (!DeleteRowsTableMusics())
            {

            }

        }

        internal bool AddMusic(string filePath, string musicTile, string artist, string album, int year, int track, int duration, string genre)
        {
            int idArtist = GetRowId(tableArtists, colArtist, artist);
            int idAlbum = GetRowId(tableAlbuns, colAlbum, album, colYear, year.ToString());
            int idGenre = GetRowId(tableGenres, colGenre, genre);

            int result = 0;

            string sql = "INSERT INTO " + tableAlbuns + "(" + colFilePath + ", " + colIdArtist + ", " + colTrack + ", " + colDuration + ", " + colIdAlbum + ", " + colTitle + ", " + colIdGenre + ") VALUES (" +
                "\"" + filePath + "\", \"" + idArtist + "\", \"" + track + "\", \"" + duration + "\", \"" + idAlbum + "\", \"" + musicTile.Replace("\"", "'") + "\");";

            using SQLiteCommand command = new SQLiteCommand(database);
            {
                command.CommandText = sql;
                result = command.ExecuteNonQuery();
            }
            return result > 0;
        }

        public List<Music> GetMusics()
        {
            string sql = "SELECT " +
                tableMusics + "." + colRowId + "," +
                tableArtists + "." + colArtist + "," +
                tableMusics + "." + colTitle + "," +
                tableMusics + "." + colTrack + "," +
                tableAlbuns + "." + colAlbum + "," +
                tableGenres + "." + colGenre + "," +
                tableMusics + "." + colDuration + "," +
                tableAlbuns + "." + colYear + "," +
                tableMusics + "." + colFilePath + " " +
                "FROM " +
                tableMusics + " " +
                "INNER JOIN " + tableArtists + " ON " + tableArtists + "." + colRowId + " = " + tableMusics + "." + colIdArtist + " " +
                "INNER JOIN " + tableAlbuns + " ON " + tableAlbuns + "." + colRowId + " = " + tableMusics + "." + colIdAlbum + " " +
                "INNER JOIN " + tableGenres + " ON " + tableGenres + "." + colRowId + " = " + tableMusics + "." + colIdGenre + " " +
                "ORDER BY" +
                tableMusics + "." + colTitle + "," +
                tableArtists + "." + colArtist + ";";

            SQLiteCommand command = new SQLiteCommand(database);
            command.CommandText = sql;

            List<Music> musicList = new List<Music>();
            int seq = 0;
            command.Prepare();
            using SQLiteDataReader reader = command.ExecuteReader();
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        seq++;
                        Music item = new Music();
                        item.idServer = reader.GetInt32(0);
                        item.artist = reader.GetString(1);
                        item.album = reader.GetString(4);
                        item.year = reader.GetString(7);
                        item.track = reader.GetInt32(3);
                        item.musicTitle = reader.GetString(2);
                        item.genre = reader.GetString(5);
                        item.duration = reader.GetInt32(6);
                        item.filePath = reader.GetString(8);

                        musicList.Add(item);

                    }
                    reader.Close();
                }
            }
            return musicList;
        }

        public List<Album> GetAlbuns()
        {
            string sqlAlbuns = "SELECT " +
                tableMusics + "." + colIdAlbum + "," +
                tableAlbuns + "." + colAlbum + "," +
                tableArtists + "." + colArtist + "," +
                tableAlbuns + "." + colYear + "," +
                tableGenres + "." + colGenre + " " +
                "FROM " +
                tableMusics + " " +
                "INNER JOIN " + tableArtists + " ON " + tableArtists + "." + colRowId + " = " + tableMusics + "." + colIdArtist + " " +
                "INNER JOIN " + tableAlbuns + " ON " + tableAlbuns + "." + colRowId + " = " + tableMusics + "." + colIdAlbum + " " +
                "INNER JOIN " + tableGenres + " ON " + tableGenres + "." + colRowId + " = " + tableMusics + "." + colIdGenre + " " +
                "ORDER BY" +
                tableAlbuns + "." + colAlbum + "," +
                tableArtists + "." + colArtist + "," +
                tableAlbuns + "." + colYear + "," +
                tableMusics + "." + colTitle + "," +
                tableMusics + "." + colTrack + ";";

            SQLiteCommand commandAlbum = new SQLiteCommand(database);
            commandAlbum.CommandText = sqlAlbuns;

            List<Album> albumList = new List<Album>();
            int seqAlbum = 0;
            commandAlbum.Prepare();
            using SQLiteDataReader readerAlbum = commandAlbum.ExecuteReader();
            {
                if (readerAlbum.HasRows)
                {
                    while (readerAlbum.Read())
                    {
                        Album itemAlbum = new Album();
                        int idAlbum  = readerAlbum.GetInt32(0);
                        itemAlbum.album = readerAlbum.GetString(1);
                        itemAlbum.artist = readerAlbum.GetString(2);
                        itemAlbum.year = readerAlbum.GetString(3);
                        itemAlbum.genre = readerAlbum.GetString(4);

                        string sqlMusics = "SELECT " +
                            tableMusics + "." + colRowId + "," +
                            tableMusics + "." + colTrack + "," +
                            tableMusics + "." + colTitle + "," +
                            tableMusics + "." + colDuration + "," +
                            tableMusics + "." + colFilePath + " " +
                            "FROM " +
                            tableMusics + " " +
                            "WHERE " +
                            tableMusics + "." + colIdAlbum + " = " + idAlbum +
                            "ORDER BY" +
                            tableMusics + "." + colTrack + "," +
                            tableMusics + "." + colTitle + ";";

                        SQLiteCommand commandMusic = new SQLiteCommand(database);
                        commandMusic.CommandText = sqlMusics;

                        using SQLiteDataReader readerMusic = commandMusic.ExecuteReader();
                        {
                            if (readerMusic.HasRows)
                            {
                                int seqMusic = 0;
                                while (readerMusic.Read())
                                {
                                    seqMusic++;

                                    AlbumMusic itemMusic = new AlbumMusic();
                                    itemMusic.idServer = readerMusic.GetString(0);
                                    itemMusic.track = readerMusic.GetInt32(1);
                                    itemMusic.musicTitle = readerMusic.GetString(2);
                                    itemMusic.duration = readerMusic.GetInt32(3);
                                    itemMusic.filePath = readerMusic.GetString(4);

                                    itemAlbum.music.Add(itemMusic);
                                }
                                readerMusic.Close();
                            }
                        }
                        albumList.Add(itemAlbum);
                    }
                    readerAlbum.Close();
                }
            }
            return albumList;
        }

        internal int GetRowId(String table, String column1, String value1, String column2 = "", String value2 = "")
        {
            SQLiteCommand command = new SQLiteCommand(database);
            if (column2.Length > 0 && value2.Length > 0)
            {
                command.CommandText = "SELECT " + colRowId + " FROM @table WHERE @column_1 = @value_1 AND @column_2 = @value_2";
                command.Parameters.AddWithValue("@table_name", table);
                command.Parameters.AddWithValue("@column_1", column1);
                command.Parameters.AddWithValue("@value_1", value1);
                command.Parameters.AddWithValue("@column_2", column2);
                command.Parameters.AddWithValue("@value_2", value2);
            }
            else
            {
                command.CommandText = "SELECT " + colRowId + " FROM @table WHERE @column_1 = @value_1";
                command.Parameters.AddWithValue("@table_name", table);
                command.Parameters.AddWithValue("@column_1", column1);
                command.Parameters.AddWithValue("@value_1", value1);
            }
            command.Prepare();
            int result = 0;
            using SQLiteDataReader reader = command.ExecuteReader();
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        result = reader.GetInt32(0);
                    }
                    reader.Close();
                }
            }
            return result;
        }

        private void CreateTables()
        {
            if (!TableExists(tableDirectories))
            {
                CreateTableDirectories();
            }

            if (!TableExists(tableMusics))
            {
                CreateTableMusic();
            }

            if (!TableExists(tableArtists))
            {
                CreateTableArtists();
            }

            if (!TableExists(tableAlbuns))
            {
                CreateTableAlbuns();
            }

            if (!TableExists(tableGenres))
            {
                CreateTableGenres();
            }
        }

        private bool TableExists(string tableName)
        {
            bool result = false;

            SQLiteCommand command = new SQLiteCommand(database);
            command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name = @table_name";
            command.Parameters.AddWithValue("@table_name", tableName);
            command.Prepare();
            using SQLiteDataReader reader = command.ExecuteReader();
            {
                result = reader.HasRows;
            }
            return result;
        }

        private bool CreateTable(string sql)
        {
            int result = 0;

            using SQLiteCommand command = new SQLiteCommand(database);
            {
                command.CommandText = sql;
                result = command.ExecuteNonQuery();
            }
            return result > 0;
        }

        private bool DeleteRows(string table)
        {
            int result = 0;

            using SQLiteCommand command = new SQLiteCommand(database);
            {
                command.CommandText = "DELETE FROM " + table;
                result = command.ExecuteNonQuery();
            }
            return result > 0;
        }

        private void CreateTableMusic()
        {
            string sqlCreateTableMusic = "CREATE TABLE IF NOT EXISTS " + tableMusics + "(" +
                colFilePath + " CHAR(255) PRIMARYKEY NOT NULL, " +
                colIdArtist + " INT, " +
                colIdAlbum + " INT, " +
                colDuration + " INT, " +
                colTrack + " INT, " +
                colTitle + " CHAR(255), " +
                colIdGenre + " INT);";
            CreateTable(sqlCreateTableMusic);
        }

        private bool DeleteRowsTableMusics()
        {
            return DeleteRows(tableMusics);
        }

        private void CreateTableArtists()
        {
            string sqlCreateTableArtists = "CREATE TABLE IF NOT EXISTS " + tableArtists + "(" +
                colArtist + " CHAR(255) PRIMARYKEY NOT NULL);";
            CreateTable(sqlCreateTableArtists);
        }

        private bool DeleteRowsTableArtists()
        {
            return DeleteRows(tableArtists);
        }

        private void CreateTableAlbuns()
        {
            string sqlCreateTableAlbuns = "CREATE TABLE IF NOT EXISTS " + tableAlbuns + "(" +
                colAlbum + " CHAR(255) PRIMARYKEY NOT NULL, " +
                colYear + " CHAR(4));";
            CreateTable(sqlCreateTableAlbuns);
        }

        private bool DeleteRowsTableAlbuns()
        {
            return DeleteRows(tableAlbuns);
        }

        private void CreateTableGenres()
        {
            string sqlCreateTableGenres = "CREATE TABLE IF NOT EXISTS " + tableGenres + "(" +
                colGenre + " CHAR(255) PRIMARYKEY NOT NULL);";
            CreateTable(sqlCreateTableGenres);
        }

        private bool DeleteRowsTableGenres()
        {
            return DeleteRows(tableGenres);
        }

        private void CreateTableDirectories()
        {
            string sqlCreateTableDir = "CREATE TABLE IF NOT EXISTS " + tableDirectories + "(" +
                colDirPath + " CHAR(255) PRIMARYKEY NOT NULL, " +
                colDirName + " CHAR(75));";
            CreateTable(sqlCreateTableDir);
        }

        public List<MusicDirectory> GetDirectories()
        {
            string sql = "SELECT " +
                tableDirectories + "." + colRowId + "," +
                tableDirectories + "." + colDirName + "," +
                tableDirectories + "." + colDirPath + " " +
                "FROM " +
                tableDirectories +
                "ORDER BY" +
                tableDirectories + "." + colDirName + ";";

            SQLiteCommand command = new SQLiteCommand(database);
            command.CommandText = sql;

            List<MusicDirectory> dirList = new List<MusicDirectory>();
            int count = 0;
            command.Prepare();
            using SQLiteDataReader reader = command.ExecuteReader();
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        count++;
                        MusicDirectory item = new MusicDirectory();
                        item.name = reader.GetString(1);
                        item.path = reader.GetString(2);

                        dirList.Add(item);

                    }
                    reader.Close();
                }
            }
            return dirList;
        }

        internal bool AddDirectory(string dirPath)
        {
            int result = 0;
            string sql = "INSERT INTO " + tableDirectories + "(" + colDirPath + ") VALUES (\"" + dirPath + "\");";
            using SQLiteCommand command = new SQLiteCommand(database);
            {
                command.CommandText = sql;
                result = command.ExecuteNonQuery();
            }
            return result > 0;
        }
    }



}
