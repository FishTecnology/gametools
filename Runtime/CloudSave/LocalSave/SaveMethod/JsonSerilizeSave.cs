
//#if JSONSerializationFileSave
    using UnityEngine.Events;
    using UnityEngine;
    using System;
    using System.Collections;
// #if UNITY_WINRT && !UNITY_EDITOR
// using UnityEngine.Windows;
// #else
    using System.IO;
    using _Common.GameService.SaveAndLoad.LocalSave.SaveMethod;
    using _Common.GameService.SaveAndLoad.LocalSave.SaveMethod.Util;

//#endif

    public class JsonSerilizeSave : ISaveMethods
    {
        string saveStatus;
        string loadStatus;
        string fileCreatedMessage = "File does not exists";
#if UNITY_EDITOR
        bool prettyPrint = true;
#else
        bool prettyPrint = false;
#endif

        public void SaveString<T>(T dataToSave, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new()
        {
            saveStatus = String.Empty;
            byte[] bytes = null;
            string formattedString = JsonUtility.ToJson(dataToSave,prettyPrint);
            if (encrypted)
            {
                try
                {
                    bytes = BinarySerilizeUtil.GetBytes(formattedString);
                }
                catch (Exception e)
                {
                    saveStatus += "Serialization Error: " + e.Message;
                }

                try
                {
                    BinarySerilizeUtil.EncryptData(ref bytes);
                }
                catch (Exception e)
                {
                    saveStatus += "Encryption Error: " + e.Message;
                }
            }
            if (saveStatus == String.Empty)
            {
                formattedString = ConvertToString(bytes);
                CompleteMethod(SavedResult.Success, formattedString);
            }
            else
            {
                CompleteMethod(SavedResult.Error, saveStatus);
            }
        }

        public void Save<T>(T dataToSave, string path, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new()
        {
            byte[] bytes = null;
            saveStatus = String.Empty;
            try
            {
                bytes = BinarySerilizeUtil.GetBytes(JsonUtility.ToJson(dataToSave,prettyPrint));
            }
            catch (Exception e)
            {
                saveStatus += "Serialization Error: " + e.Message;
            }

            if (encrypted)
            {
                try
                {
                    BinarySerilizeUtil.EncryptData(ref bytes);
                }
                catch (Exception e)
                {
                    saveStatus += "Encryption Error: " + e.Message;
                }
            }

            try
            {
                File.WriteAllBytes(path, bytes);
            }
            catch (Exception e)
            {
                saveStatus += "File Write Error: " + e.Message;
            }
            if (CompleteMethod != null)
            {
                if (saveStatus == String.Empty)
                {
                    CompleteMethod(SavedResult.Success, saveStatus);
                }
                else
                {
                    CompleteMethod(SavedResult.Error, saveStatus);
                }
            }
        }
        public void LoadString<T>(string stringToLoad, UnityAction<T, SavedResult, string> LoadCompleteMethod, bool encrypted) where T : class, new()
        {
            T deserializedData = new T();
            loadStatus = String.Empty;
            if (encrypted)
            {
                byte[] bytes = ConvertToBytes(stringToLoad);
                BinarySerilizeUtil.DecryptData(ref bytes);
                deserializedData = JsonUtility.FromJson<T>(BinarySerilizeUtil.GetString(bytes));
            }
            else
            {
                try
                {
                    deserializedData = JsonUtility.FromJson<T>(stringToLoad);
                }
                catch (Exception e)
                {
                    loadStatus += "Deserialization Error: " + e.Message;
                }
            }


            if (loadStatus == String.Empty)
            {
                LoadCompleteMethod(deserializedData, SavedResult.Success, loadStatus);
                return;
            }
            LoadCompleteMethod(null, SavedResult.Error, loadStatus);
        }

        public void Load<T>(string path, UnityAction<T, SavedResult, string> LoadCompleteMethod, bool encrypted) where T : class, new()
        {
            loadStatus = String.Empty;
            byte[] bytes = ReadFromFile<T>(path);
            if (bytes != null)
            {
                if (encrypted)
                {
                    try
                    {
                        BinarySerilizeUtil.DecryptData(ref bytes);
                    }
                    catch (Exception e)
                    {
                        loadStatus += "Decryption Error: " + e.Message;
                    }
                }
                T deserializedData = new T();
                try
                {
                    deserializedData = JsonUtility.FromJson<T>(BinarySerilizeUtil.GetString(bytes));
                }
                catch (Exception e)
                {
                    loadStatus += "Deserialization Error: " + e.Message;
                }

                if (loadStatus == String.Empty)
                {
                    LoadCompleteMethod(deserializedData, SavedResult.Success, loadStatus);
                    return;
                }
            }
            LoadCompleteMethod(null, SavedResult.Error, loadStatus);
        }

        public void ClearFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }


        public void ClearAllData(string path)
        {
            if (Directory.Exists(path))
            {
#if !UNITY_WINRT
                string[] files = Directory.GetFiles(path);
                foreach (string file in files)
                {
                    File.Delete(file);
                }
#else
            Directory.Delete(path);
            Directory.CreateDirectory(path);          
#endif
            }
        }


        byte[] ReadFromFile<T>(string path) where T : class, new()
        {
            if (File.Exists(path))
            {
                return File.ReadAllBytes(path);
            }
            loadStatus = fileCreatedMessage + " " + path;
            return null;
        }


        string ConvertToString(byte[] bytes)
        {
            return System.Convert.ToBase64String(bytes);
        }


        byte[] ConvertToBytes(string content)
        {
            return System.Convert.FromBase64String(content);
        }

    }
//#endif

