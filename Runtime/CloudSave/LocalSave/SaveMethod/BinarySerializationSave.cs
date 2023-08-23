// #if BinarySerializationFileSave
   using UnityEngine.Events;
// #if UNITY_WINRT && !UNITY_EDITOR
// using UnityEngine.Windows;
// #else
     using System.IO;
     using UnityEngine;
     using System;
   using _Common.GameService.SaveAndLoad.LocalSave.SaveMethod.Util;

// #endif


namespace _Common.GameService.SaveAndLoad.LocalSave.SaveMethod{
    public class BinarySerializationSave:ISaveMethods{
      public void SaveString<T>(T dataToSave, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new()
        {
            string saveStatus = String.Empty;
            byte[] bytes = null;
            try
            {
                bytes = BinarySerilizeUtil.SerializeProperties(dataToSave);
            }
            catch(Exception e)
            {
                saveStatus += "Serialization Error: " + e.Message;
            }

            if (encrypted)
            {
                BinarySerilizeUtil.EncryptData(ref bytes);
            }
          
            if (saveStatus == String.Empty)
            {
                string formattedString = ConvertToString(bytes);
                CompleteMethod(SavedResult.Success, formattedString);
            }
            else
            {
                CompleteMethod(SavedResult.Error, saveStatus);
            }
        }

        public void Save<T>(T dataToSave, string path, UnityAction<SavedResult, string> CompleteMethod, bool encrypted) where T : class, new()
        {
            byte[] bytes = BinarySerilizeUtil.SerializeProperties(dataToSave);

            if (encrypted) {
                BinarySerilizeUtil.EncryptData(ref bytes);
            }
            File.WriteAllBytes(path, bytes);
            if (CompleteMethod != null) {
                CompleteMethod(SavedResult.Success, "");
            }
        }


        public void LoadString<T>(string stringToLoad, UnityAction<T, SavedResult, string> LoadCompleteMethod, bool encrypted) where T : class, new()
        {
            byte[] bytes = ConvertToBytes(stringToLoad);

            if (encrypted)
            {
                BinarySerilizeUtil.DecryptData(ref bytes);
            }

            T deserializedData = new T();
            string loadStatus = String.Empty;
            try
            {
                deserializedData = BinarySerilizeUtil.DeserializeProperties<T>(bytes);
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
            LoadCompleteMethod(null, SavedResult.Error, loadStatus);
        }

        public void Load<T>(string path, UnityAction<T, SavedResult, string> LoadCompleteMethod, bool encrypted) where T : class, new()
        {
            byte[] bytes = ReadFromFile<T>(path);
            if (bytes != null)
            {
                if (encrypted)
                {
                    BinarySerilizeUtil.DecryptData(ref bytes);
                }
                LoadCompleteMethod(BinarySerilizeUtil.DeserializeProperties<T>(bytes), SavedResult.Success, "");
                return;
            }
            LoadCompleteMethod(new T(), SavedResult.Success, "File Was Created");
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
}
