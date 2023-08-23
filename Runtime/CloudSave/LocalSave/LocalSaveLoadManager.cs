using _Common.GameService.SaveAndLoad.LocalSave.SaveMethod;
using UnityEngine;
using UnityEngine.Events;

namespace Core.SaveLoad.LocalSave{
    public class LocalSaveLoadManager {
           static ISaveMethods saveMethod;


//#if JSONSerializationGooglePlaySave
    static ISaveMethods cloudSaveMethod;
//#endif

    static LocalSaveLoadManager instance;
    public static LocalSaveLoadManager Instance {
        get {
            if (instance == null)
            {
                instance = new LocalSaveLoadManager();
                AddRequiredScript();
            }

            return instance;
        }
    }

    static void AddRequiredScript()
    {
 //#if JSONSerializationFileSave
        saveMethod = new JsonSerilizeSave();
// #endif
//
// #if JSONSerializationPlayerPrefs
//     saveMethod = new JSONSerializationPlayerPrefs();
// #endif

//#if BinarySerializationFileSave
 //   saveMethod = new BinarySerializationSave();
//#endif

// #if BinarySerializationPlayerPrefs
//     saveMethod = new BinarySerializationPlayerPrefs();
// #endif
    }


    /// <summary>
    /// 保存指定数据类型到指定路径, 并选择是否加密
    /// </summary>
    /// <param name="dataToSave">Any type of serializable class</param>
    /// <param name="path">File name path.</param>
    /// <param name="encrypt">If set to <c>true</c> encrypt.</param>
    /// <param name="CompleteMethod">Called after all is done</param>
    public void Save<T>(T dataToSave, string path, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new()
    {
        if (saveMethod == null)
        {
#if UNITY_EDITOR
            Debug.LogError("Current platform (" + UnityEditor.EditorUserBuildSettings.activeBuildTarget + ") is not added to plugin settings.");
#else
             Debug.LogError("Current platform is not added to plugin settings. Go to Window->Gley->Save and add your current platform");
#endif
            return;
        }
        saveMethod.Save<T>(dataToSave, path, CompleteMethod, encrypted);
    }

    public void SaveString<T>(T dataToSave, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new()
    {
        saveMethod.SaveString<T>(dataToSave, CompleteMethod, encrypted);
    }

    /// <summary>
    ///加载并解密指定存储对象
    /// Returns any type of serializable data
    /// If specified file does not exists, a new one is generated and the defauld values from serializeable class are saved 
    /// </summary>
    /// <param name="path">File name.</param>
    /// <param name="CompleteMethod">Called after all is done</param>
    /// <param name="encrypted">If set to <c>true</c> encrypted.</param>
    public void Load<T>(string path, UnityAction<T, SavedResult, string> CompleteMethod, bool encrypted) where T : class, new()
    {
        if (saveMethod == null)
        {
#if UNITY_EDITOR
            Debug.LogError("Current platform (" + UnityEditor.EditorUserBuildSettings.activeBuildTarget + ") is not added to plugin settings.");
#else
             Debug.LogError("Current platform is not added to plugin settings. Go to Window->Gley->Save and add your current platform");
#endif
            return;
        }
        saveMethod.Load<T>(path, CompleteMethod, encrypted);
    }
    public void LoadString<T>(string stringToLoad, UnityAction<T, SavedResult, string> LoadCompleteMethod, bool encrypted) where T : class, new()
    {
        saveMethod.LoadString<T>(stringToLoad, LoadCompleteMethod, encrypted);
    }

        public void ClearAllData(string path)
    {
        if (saveMethod == null)
        {
#if UNITY_EDITOR
            Debug.LogError("Current platform (" + UnityEditor.EditorUserBuildSettings.activeBuildTarget + ") is not added to plugin settings. ");
#else
             Debug.LogError("Current platform is not added to plugin settings. Go to Window->Gley->Save and add your current platform");
#endif
            return;
        }
        saveMethod.ClearAllData(path);
    }


    public void ClearFIle(string path)
    {
        if (saveMethod == null)
        {
            Debug.LogError("Current platform is not added to plugin settings. ");
            return;
        }
        saveMethod.ClearFile(path);
    }
    }
}