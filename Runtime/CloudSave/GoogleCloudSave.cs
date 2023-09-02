#if UseGooglePlayGamesPlugin
//https://github.com/playgameservices/play-games-plugin-for-unity#saving-game-state-to-the-cloud

using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
#endif


using System;
using System.Globalization;
using System.Runtime.Serialization.Formatters.Binary;
using _Common.GameService.SaveAndLoad.LocalSave.SaveMethod.Util;


using UnityEngine;
using UnityEngine.Events;

[Flags]
public enum PlayServiceError
{
   None,
   Timeout,
   NotAuthenticated,
   SaveGameNotEnabled,
   CloudSaveNameNotSet,
        
}



[Flags]
public enum SaveMethod : byte{
   LocalFile,
   GoogleCloud,
}

#if UseGooglePlayGamesPlugin


[Serializable]
public class GoogleCloudSave{
   //向Google请求（取或是存）存储都是以byte流进行存储的
   private static GoogleCloudSave instance;
   public static GoogleCloudSave Instance
   {
      get
      {
         if (instance == null)
         {
            instance = new GoogleCloudSave();
         }
         return instance;
      }
   }
   // [Header("Config")] 
   // [SerializeField] private SaveMethod _saveMethod;
   // [SerializeField] private SaveMethod _loadMethod;
   //
   // [Header("Local")] 
   // [SerializeField] private string savefileName = "data.ss";
   
 
   
 

   
   private BinaryFormatter _formatter;
   public Action<SavedGameRequestStatus> OnSave;
   public Action<SavedGameRequestStatus> OnLoad;

   private byte[] data;
   // public void Init() {
   //    _formatter = new BinaryFormatter();
   //  
   // }
   
   // private byte[] SerializeState<T>(T dataToSave)where T:class ,new (){
   //    using var ms=new MemoryStream();
   //    // _formatter.Serialize(ms,Account);
   //    BinarySerilizeUtil.SerializeProperties(dataToSave);
   //    return ms.GetBuffer();
   // }
   
   // private PlayerAccount DeserializeState(byte[] data) {
   //    using (MemoryStream ms=new MemoryStream(data)) {
   //       return (PlayerAccount) _formatter.Deserialize(ms);
   //    }
   // }
   
   
   //Google Cloud 
   public void SaveToCloud<T>(T fileToSave,string cloudFileName,DataSource dataSource,ConflictResolutionStrategy conflictResolutionStrategy, Action<PlayServiceError> errorCallBack = null)where T:class ,new(){
      data = BinarySerilizeUtil.SerializeProperties(fileToSave);
      //Touch(Open) first
      OpenCloudSave(cloudFileName,dataSource,conflictResolutionStrategy,OnOpenedResponse,errorCallBack);
   }


   private void OnOpenedResponse(SavedGameRequestStatus status,ISavedGameMetadata meta) {
      if (status==SavedGameRequestStatus.Success) {
        // var data = SerializeState();//blob
     
       SavedGameMetadataUpdate update = new SavedGameMetadataUpdate.Builder()
          .WithUpdatedDescription("last save:" + DateTime.Now.ToString(CultureInfo.InvariantCulture)).Build();//还可以附带png，游戏时间等进行Build
       //还可以 With一些其他东西....
#if UNITY_ANDROID
var platform =  ( PlayGamesPlatform) Social.Active;
#endif
      // var platform = Social.Active;
       
#if UNITY_ANDROID
       platform.SavedGame.CommitUpdate(meta,update,data,SaveCallback);//上传数据，必须要有callback，不然上传时没电之类的根本无法预知
#endif
      }
      else {
         OnSave?.Invoke(status);//不成功的时候也会触发，只是status不会是Success了
      }
   }
   
     
   private void SaveCallback(SavedGameRequestStatus status, ISavedGameMetadata meta) {
      OnSave?.Invoke(status);//所以在Test中可以注册，也是这么做的
   }
  
   public void LoadFromCloud<T>(string cloudFileName,DataSource dataSource,ConflictResolutionStrategy conflictResolutionStrategy,UnityAction<T> LoadComplete,Action< PlayServiceError> errorCallBack = null)where T:class ,new (){
      OpenCloudSave(cloudFileName,dataSource,conflictResolutionStrategy,OnLoadResponse, errorCallBack);
     // fileToLoad=BinarySerilizeUtil.DeserializeProperties<>()
     LoadComplete( BinarySerilizeUtil.DeserializeProperties<T>(data));
   }

   private void OnLoadResponse(SavedGameRequestStatus status, ISavedGameMetadata meta) {
      if (status==SavedGameRequestStatus.Success) {
#if UNITY_ANDROID
var platform =  ( PlayGamesPlatform) Social.Active;
#endif
       //  var platform = Social.Active;
#if UNITY_ANDROID
    platform.SavedGame.ReadBinaryData(meta,LoadCallback);
#endif
      }
      else {
         OnLoad?.Invoke(status);
      }
   }

   // private void OnLoadResponse( SavedGameRequestStatus status,ISavedGameMetadata meta){
   //    if (status==SavedGameRequestStatus.Success) {
   //       var platform = (PlayGamesPlatform) Social.Active;
   //       platform.SavedGame.ReadBinaryData(meta,LoadCallback);
   //    }
   //    else {
   //       OnLoad?.Invoke(status);
   //    }
   // }



   private void LoadCallback(SavedGameRequestStatus status, byte[] _bytes) {
    //  Account = DeserializeState(data);
      data = _bytes;
      OnLoad?.Invoke(status);
   }


   private void OpenCloudSave(string cloudFileName,DataSource dataSource,ConflictResolutionStrategy conflictResolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> openCloudCallback,
      Action<PlayServiceError> error) {
      PlayServiceError e = PlayServiceError.None;
      if (!Social.localUser.authenticated) {
         e |= PlayServiceError.NotAuthenticated;
      }

      // if (EnableSavedGames) {
      //     已被移除 https://github.com/playgameservices/play-games-plugin-for-unity/issues/3150
      // }
      if (string.IsNullOrWhiteSpace(cloudFileName)) {
         e |= PlayServiceError.CloudSaveNameNotSet;
      }

      if (e!=PlayServiceError.None) {
         error?.Invoke(e);
      }
#if UNITY_ANDROID
var platform =  ( PlayGamesPlatform) Social.Active;
#endif
     // var platform = Social.Active;
#if UNITY_ANDROID
    platform.SavedGame.OpenWithAutomaticConflictResolution(cloudFileName,dataSource,conflictResolutionStrategy,openCloudCallback);
#endif
   }

}
#else



[Serializable]
public class GoogleCloudSave
{
   //向Google请求（取或是存）存储都是以byte流进行存储的
   private static GoogleCloudSave instance;

   public static GoogleCloudSave Instance {
      get {
         if (instance == null) {
            instance = new GoogleCloudSave();
         }

         return instance;
      }
   }

 public void SaveToCloud<T>(T fileToSave,string cloudFileName,DataSource dataSource,ConflictResolutionStrategy conflictResolutionStrategy, Action<PlayServiceError> errorCallBack = null)where T:class ,new(){
     Debug.LogWarning("未监测到GooglePlayGames插件");
   }

 public void LoadFromCloud<T>(string cloudFileName,DataSource dataSource,ConflictResolutionStrategy conflictResolutionStrategy,UnityAction<T> LoadComplete,Action< PlayServiceError> errorCallBack = null)where T:class ,new (){
      Debug.LogWarning("未监测到GooglePlayGames插件");
   }

}
#endif
