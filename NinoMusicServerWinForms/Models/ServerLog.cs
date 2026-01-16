using System;

namespace NinoMusicServer.Models
{
    public enum ServerLogType
    {
        Info,
        Error,
        Warning
    }

    public class ServerLog
    {
        public DateTime DateTime { get; set; }
        public ServerLogType Type { get; set; }
        public string Description { get; set; } = string.Empty;

        public ServerLog(DateTime dateTime, ServerLogType type, string description)
        {
            DateTime = dateTime;
            Type = type;
            Description = description;
        }
    }
}
