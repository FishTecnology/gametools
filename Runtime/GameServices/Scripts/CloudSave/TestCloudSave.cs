// using System;
// using GooglePlayGames.BasicApi.SavedGame;
// using TMPro;
// using UnityEngine;
//
// namespace _Common.GameServeice.CloudSave{
//     public class TestCloudSave : MonoBehaviour{
//         [SerializeField] private TextMeshProUGUI debugText;
//
//         private void Start() {
//              CloudSaveManager.Instance.OnSave += AfterSave;
//              CloudSaveManager.Instance.OnLoad += AfterLoad;
//         }
//
//         public void AfterSave(SavedGameRequestStatus status) {
//             switch (status) {
//                 case SavedGameRequestStatus.Success:
//                     //简答设置一下
//                     CloudSaveManager.Instance.Account.SaveCount++;
//                     CloudSaveManager.Instance.Account.LastSaveTime = DateTime.Now;
//                     debugText.text = "Saving...:" + CloudSaveManager.Instance.Account.SaveCount.ToString() +
//                                      " at " + CloudSaveManager.Instance.Account.LastSaveTime;
//                     break;
//                 default:
//                     debugText.text = status.ToString();
//                    break;
//             }
//         }
//
//         public void AfterLoad(SavedGameRequestStatus status) {
//             try {
//                 switch (status) {
//                     case SavedGameRequestStatus.Success:
//                         debugText.text = "Loaded from Cloud:" +
//                                          CloudSaveManager.Instance.Account.SaveCount.ToString() + " from " +
//                                          CloudSaveManager.Instance.Account.LastSaveTime;
//                         break;
//                     default:
//                         debugText.text = status.ToString();
//                       break;
//                 }
//             }
//             catch (Exception e) {
//                Debug.Log(e);
//             }
//         }
//
//         private void OnPlayError(PlayServiceError obj) {
//             debugText.text = obj.ToString();
//         }
//
//         //Btn
//         public void OnSaveBtn() {
//             CloudSaveManager.Instance.SaveToCloud(OnPlayError);
//             debugText.text = "Saving to cloud....";
//         }
//
//         public void OnLoadBtn() {
//             CloudSaveManager.Instance.LoadFromCloud(OnPlayError);
//             debugText.text = "Loading from cloud....";
//         }
//
//         public void OnLoginBtn() {
//             debugText.text = "Login....";
//             PlayService.Instance.SignIn(OnLoginSuccess, OnLoginFail);
//         }
//
//         public void OnLogoutBtn() {
//             debugText.text = "Logged out!";
//             PlayService.Instance.SignOut();
//         }
//
//         //CALL BACK
//         private void OnLoginSuccess() {
//             OnLoadBtn();//登录成功就进行加载
//             debugText.text = "Successful login! Attempting to load save file";
//         }
//
//         private void OnLoginFail() {
//             debugText.text = "Failed to log in";
//         }
//     }
// }