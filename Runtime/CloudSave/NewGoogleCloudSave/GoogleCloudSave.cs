// using System;
// using _Common.GameServeice.CloudSave.NewGoogleCloudSave;
// using _Common.GameService.SaveAndLoad.LocalSave.SaveMethod;
// using GooglePlayGames;
// using GooglePlayGames.BasicApi;
// using GooglePlayGames.BasicApi.SavedGame;
// using UnityEngine;
// using UnityEngine.Events;
//
// namespace CloudSave.NewGoogleCloudSave
// {
//     //https://github.com/playgameservices/play-games-plugin-for-unity#saving-game-state-to-the-cloud
//     [Serializable]
//     public class GoogleCloudSave:ICoudSaveClass.ICloudSaveClass
//     {
//         //基础设置
//         [SerializeField] private string cloudSaveName = "";
//         [SerializeField] private DataSource dataSource;
//         [SerializeField] private ConflictResolutionStrategy conflictResolutionStrategy;
//         private BinarySerializationSave bs;
//         public void Init() {
//           bs = new BinarySerializationSave();
//         }
//         
//         
//         public void Upload<T>(T dataToSave, string pathToFile, UnityAction<ICoudSaveClass.CloudSaveResult, string> completeMethod, bool encryp) {
//             OpenCloudSave(OnOpenSuccess,error);
//         }
//
//         public void Download(int playerID, string pathToFile, UnityAction<string, ICoudSaveClass.CloudSaveResult> DownloadCompleteMethod, bool encrypted) {
//            OpenCloudSave();
//         }
//         
//         
//         
//         
//         
//         
//         
//         
//         //Callbacks Handler
//         private void OnOpenSuccess(SavedGameRequestStatus status, ISavedGameMetadata meta) {
//             
//         }
//
//         private void OpenCloudSave(Action<SavedGameRequestStatus, ISavedGameMetadata> openCloudCallback,
//             Action<PlayServiceError> error) {
//             PlayServiceError e = PlayServiceError.None;
//             if (!Social.localUser.authenticated) {
//                 e |= PlayServiceError.NotAuthenticated;
//             }
//
//             // if (EnableSavedGames) {
//             //     已被移除 https://github.com/playgameservices/play-games-plugin-for-unity/issues/3150
//             // }
//             if (string.IsNullOrWhiteSpace(cloudSaveName)) {
//                 e |= PlayServiceError.CloudSaveNameNotSet;
//             }
//
//             if (e!=PlayServiceError.None) {
//                 error?.Invoke(e);
//             }
//
//             var platform = (PlayGamesPlatform)Social.Active;
//             platform.SavedGame.OpenWithAutomaticConflictResolution(cloudSaveName,dataSource,conflictResolutionStrategy,openCloudCallback);
//         }
//         
//         
//       
//     }
// }