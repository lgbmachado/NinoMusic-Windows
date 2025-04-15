using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NinoMusicServer.Models
{
    internal class Album
    {
        public int seq { get; set; }
        public string album { get; set; }
        public string artist { get; set; }
        public string year { get; set; }
        public string genre { get; set; }
        public List<AlbumMusic> music { get; set; }
    }

    internal class AlbumMusic
    {
        public int seq { get; set; }
        public string idServer { get; set; }
        public int track { get; set; }
        public string musicTitle { get; set; }
        public int duration { get; set; }
        public string filePath { get; set; }
    }
}
