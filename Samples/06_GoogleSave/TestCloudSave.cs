#if UseGooglePlayGamesPlugin
using _Common.GameServeice.CloudSave;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
#endif

using System;
using UnityEngine;
using UnityEngine.UI;

namespace Samples.TestGoogleSave{
    public class TestCloudSave : MonoBehaviour{
        [SerializeField] private Text debugText;
       
        private GameValue _gameValue;
        public  GameValue GameValue { get; set; }
        
        [Header("Save Settings")]
        [SerializeField] private bool enableCloudSave;

        [SerializeField] private string cloudFileName = "";
        [SerializeField] private DataSource dataSource;
        [SerializeField] private ConflictResolutionStrategy conflictResolutionStrategy;
        
        private void Awake() {
           
            GameValue = new GameValue();
            GameServices.Instance.LogIn(LoginComplete);
        }

        private void Start() {
             GoogleCloudSave.Instance.OnSave += AfterSave;
             GoogleCloudSave.Instance.OnLoad += AfterLoad;
            
        }

        private void LoginComplete(bool complete) {
            debugText.text = complete ? "Successful login! Attempting to load save file" : "Failed to log in";
        }
        
        public void AfterSave(SavedGameRequestStatus status) {
            switch (status) {
                case SavedGameRequestStatus.Success:
                    //简答设置一下
                   // GoogleCloudSave.Instance.GameValue.SaveCount++;
                  GameValue.SaveCount++;
                 //   GoogleCloudSave.Instance.GameValue.LastSaveTime = DateTime.Now;
                   GameValue.LastSaveTime = DateTime.Now;
                    debugText.text = "Saving...:" + GameValue.SaveCount.ToString() +
                                     " at " + GameValue.LastSaveTime;
                    break;
                default:
                    debugText.text = status.ToString();
                   break;
            }
        }

        public void AfterLoad(SavedGameRequestStatus status) {
            try {
                switch (status) {
                    case SavedGameRequestStatus.Success:
                        debugText.text = "Loaded from Cloud:" +
                                         GameValue.SaveCount.ToString() + " from " +
                                        GameValue.LastSaveTime;
                        break;
                    default:
                        debugText.text = status.ToString();
                      break;
                }
            }
            catch (Exception e) {
               Debug.Log(e);
            }
        }

        private void OnPlayError(PlayServiceError obj) {
            debugText.text = obj.ToString();
        }
        

        private void OnLoadSuccess(GameValue data) {
            GameValue = data;
        }


        private void OnError(PlayServiceError playerServiceError) {
            Debug.LogWarning($"服务错误：{playerServiceError}");
        }
        
        //-------------------------------Btn-------------------------------------
        public void Login() {
            debugText.text = "Login....";
            GameServices.Instance.LogIn();
          //  PlayService.Instance.SignIn(OnLoginSuccess, OnLoginFail);
        }

        public void Logout() {
            debugText.text = "Logged out!";
         //   PlayService.Instance.SignOut();
        }

        public void SaveToCloud() {
            GoogleCloudSave.Instance.SaveToCloud(GameValue,cloudFileName,dataSource,conflictResolutionStrategy,OnPlayError);
            debugText.text = "Saving to cloud....\n";
        }

        public void LoadFromCloud() {
            GoogleCloudSave.Instance.LoadFromCloud<GameValue>(cloudFileName,dataSource,conflictResolutionStrategy,OnLoadSuccess,OnError);
            debugText.text = "Loading from cloud....";
        }
        
        
        public void OnGUI() {
            if (GUI.Button(new Rect(20,20,1000,200),"Save To Cloud")) {
                SaveToCloud();
             
            }
            if (GUI.Button(new Rect(20,450,1000,200),"Load Cloud Save")) {
                LoadFromCloud();
            }

            // if (GUI.Label(new Rect(200,20,250,200),)) {
            //     
            // }
        }
 
    }
}