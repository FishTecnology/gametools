using UnityEngine.Events;

namespace _Common.GameServeice.CloudSave.NewGoogleCloudSave
{
    public class ICoudSaveClass
    {
        public enum CloudSaveResult
        {
            None,
            Timeout,
            NotAuthenticated,
            SaveGameNotEnabled,
            CloudSaveNameNotSet,
        }
        public interface ICloudSaveClass
        {
            void Upload<T>(T dataToSave, string pathToFile, UnityAction<CloudSaveResult, string> completeMethod, bool encryp);

            void Download(int playerID, string pathToFile, UnityAction<string, CloudSaveResult> DownloadCompleteMethod,
                bool encrypted);
        }
    }
}