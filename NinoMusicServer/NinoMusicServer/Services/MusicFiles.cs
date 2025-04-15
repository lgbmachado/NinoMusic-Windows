using NinoMusicServer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace NinoMusicServer.Services
{
    internal class MusicFiles
    {
        private int count = 0;
        private Database musicDb = new Database();
        List<MusicDirectory> directories = new List<MusicDirectory>();
        List<Music> musics = new List<Music>();
        List<Album> albums = new List<Album>();
        TimeSpan totalTime = 0;

        public MusicFiles()
        {
            directories = musicDb.GetDirectories();
            musics = musicDb.GetMusics();
            albums = musicDb.GetAlbuns();
        }

        void addDirectory(string dirPath)
        {
            if (musicDb.AddDirectory(dirPath))
            {
                directories = musicDb.GetDirectories();
                this.UpdateMusicDatabase();
                musics = musicDb.GetMusics();
                albums = musicDb.GetAlbuns();
                this.SaveServerInfo();

            }
        }
        void UpdateMusicDatabase()
        {
            musicDb.CleanMusicsTable();
            for (int i = 0; i < directories.Count; i++)
            {
                string[] allFiles = Directory.GetFiles(directories[i].path, "*.mp3", SearchOption.AllDirectories);
                foreach (string file in allFiles)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    if (fileInfo.Exists)
                    {
                        try
                        {
                            var tagLib = TagLib.File.Create(fileInfo.FullName);
                            string artist = string.Concat(tagLib.Tag.Performers);
                            string album = string.Concat(tagLib.Tag.Performers);
                            int year = Convert.ToInt32(tagLib.Tag.Year);
                            int track = Convert.ToInt32(tagLib.Tag.Track);
                            int duration = 0;
                            string musicTitle = string.Concat(tagLib.Tag.Title);
                            string genre = string.Concat(tagLib.Tag.Genres);
                            string filePath = fileInfo.FullName;

                            if (musicDb.AddMusic(filePath, musicTitle, artist, album, year, track, duration, genre))
                            {
                                count++;
                            }
                        }
                        catch (IOException ex)
                        {

                        }
                        catch (TagLib.CorruptFileException ex)
                        {

                        }
                    }
                }
            }
        }

        private void SaveServerInfo()
        {
            string deviceName = System.Environment.MachineName;
            string lastUpdate = DateTime.Now.ToString("yyyyMMddmmss");

            RegistryKey key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\NinoMusicServer");
            key.SetValue("ServerName", deviceName);
            key.SetValue("MusicsCount", count);
            key.SetValue("LastUpdate", lastUpdate);
        }
    }
}
