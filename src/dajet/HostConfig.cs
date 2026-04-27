namespace DaJet.Runtime
{
    internal sealed class HostConfig
    {
        public uint LogSize { get; set; } = 1024U * 1024U; // bytes
        public int LogArchiveLimit { get; set; } = 10;
        public string LogFile { get; set; } = "dajet.log";
        public string LogPath { get; set; } = string.Empty;
        public string RootPath { get; set; } = string.Empty;
        public int Refresh { get; set; } = 600; // seconds
    }
}
