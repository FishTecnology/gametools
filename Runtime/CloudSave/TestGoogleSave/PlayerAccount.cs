using System;

namespace _Common.GameServeice.CloudSave
{
    [Serializable]
    public class PlayerAccount
    {
        public DateTime LastSaveTime { get; set; }
        public int SaveCount { get; set; }
    }
    //https://youtu.be/jUNgCFRnEII?t=891
}