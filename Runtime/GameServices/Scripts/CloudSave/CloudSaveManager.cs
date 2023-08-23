// using System;
// using System.IO;
// using System.Runtime.Serialization.Formatters.Binary;
//
// //https://github.com/playgameservices/play-games-plugin-for-unity#saving-game-state-to-the-cloud
//
// using GooglePlayGames;
// using GooglePlayGames.BasicApi.SavedGame;
//
// using Runtime_LITE.Core.DesignPattern;
// using UnityEngine;
// using Random = UnityEngine.Random;
//
// [Flags]
// public enum SaveMethod : byte{
//    LocalFile,
//    GoogleCloud,
// }
//
// public class CloudSaveManager : Singleton<CloudSaveManager>{
//    // [Header("Config")] 
//    // [SerializeField] private SaveMethod _saveMethod;
//    // [SerializeField] private SaveMethod _loadMethod;
//    //
//    // [Header("Local")] 
//    // [SerializeField] private string savefileName = "data.ss";
//    
//    [Header("Logic")]
//    private PlayerAccount playerAccount;
//    private BinaryFormatter _formatter;
//    public Action<SavedGameRequestStatus> OnSave;
//    public Action<SavedGameRequestStatus> OnLoad;
//    
//    public  PlayerAccount Account { get; set; }
//
//    private void Start() {
//       _formatter = new BinaryFormatter();
//       Account = new PlayerAccount();
//    }
//
//
//    public override void Awake() {
//       base.Awake();
//       playerAccount = new PlayerAccount();//每次启动都短暂当成新玩家对待
//    }
//    
//    //2 little bad boy... 每次向Google请求（取或是存）都是以byte流进行存储的
//    private byte[] SerializeState() {
//       using (MemoryStream ms=new MemoryStream()) {
//          _formatter.Serialize(ms,Account);
//          return ms.GetBuffer();
//       }
//    }
//
//    private PlayerAccount DeserializeState(byte[] data) {
//       using (MemoryStream ms=new MemoryStream(data)) {
//          return (PlayerAccount) _formatter.Deserialize(ms);
//       }
//    }
//    
//    
//    //Google Cloud 
//    public void SaveToCloud(Action<PlayServiceError> errorCallBack = null) {
//       PlayService.Instance.OpenCloudSave(OnSaveResponse,errorCallBack);
//    }
//
//    private void OnSaveResponse(SavedGameRequestStatus status,ISavedGameMetadata meta) {
//       if (status==SavedGameRequestStatus.Success) {
//          var data = SerializeState();//blob
//          SavedGameMetadataUpdate update = new SavedGameMetadataUpdate.Builder()
//             .WithUpdatedDescription("last save:" + DateTime.Now.ToString()).Build();//还可以附带png，游戏时间等进行Build
//
//          var platform = (PlayGamesPlatform) Social.Active;
//          platform.SavedGame.CommitUpdate(meta,update,data,SaveCallback);//上传数据，必须要有callback，不然上传时没电之类的根本无法预知
//       }
//       else {
//          OnSave?.Invoke(status);//不成功的时候也会触发，只是status不会是Success了
//       }
//    }
//
//    private void SaveCallback(SavedGameRequestStatus status, ISavedGameMetadata meta) {
//       OnSave?.Invoke(status);//所以在Test中可以注册，也是这么做的
//    }
//    public void LoadFromCloud(Action<PlayServiceError> errorCallBack = null) {
//       PlayService.Instance.OpenCloudSave(OnLoadResponse, errorCallBack);
//    }
//
//    private void OnLoadResponse(SavedGameRequestStatus status,ISavedGameMetadata meta) {
//       if (status==SavedGameRequestStatus.Success) {
//          var platform = (PlayGamesPlatform) Social.Active;
//          platform.SavedGame.ReadBinaryData(meta,LoadCallback);
//       }
//       else {
//          OnLoad?.Invoke(status);
//       }
//    }
//
//    private void LoadCallback(SavedGameRequestStatus status, byte[] data) {
//       Account = DeserializeState(data);
//       OnLoad?.Invoke(status);
//    }
//
// }
