


using UnityEngine.Events;

public enum SavedResult
{
    Success,
    Error,
    EmptyData
}

namespace _Common.GameService.SaveAndLoad.LocalSave.SaveMethod{
    public interface ISaveMethods{
        void Save<T>(T dataToSave, string path, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new();
        void SaveString<T>(T dataToSave, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new();
        void Load<T>(string path, UnityAction<T, SavedResult, string> LoadCompleteMethod, bool encrypted) where T : class, new();
        void LoadString<T>(string path, UnityAction<T, SavedResult, string> LoadCompleteMethod, bool encrypted) where T : class, new();
        void ClearAllData(string path);
        void ClearFile(string path);
    }
}