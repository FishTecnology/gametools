using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine;
using UnityEngine.UI;

namespace _Common.GameServeice.CloudSave{
    public class TestCloudSave : MonoBehaviour{
        [SerializeField] private Text debugText;
       
        private PlayerAccount playerAccount;
        public  PlayerAccount Account { get; set; }
        
        [Header("Save Settings")]
        [SerializeField] private bool enableCloudSave;

        [SerializeField] private string cloudFileName = "";
        [SerializeField] private DataSource dataSource;
        [SerializeField] private ConflictResolutionStrategy conflictResolutionStrategy;
        
        private void Awake() {
           
            Account = new PlayerAccount();
            GameServices.Instance.LogIn();
        }

        private void Start() {
             GoogleCloudSave.Instance.OnSave += AfterSave;
             GoogleCloudSave.Instance.OnLoad += AfterLoad;
             
        }

        public void AfterSave(SavedGameRequestStatus status) {
            switch (status) {
                case SavedGameRequestStatus.Success:
                    //简答设置一下
                   // GoogleCloudSave.Instance.Account.SaveCount++;
                  Account.SaveCount++;
                 //   GoogleCloudSave.Instance.Account.LastSaveTime = DateTime.Now;
                   Account.LastSaveTime = DateTime.Now;
                    debugText.text = "Saving...:" + Account.SaveCount.ToString() +
                                     " at " + Account.LastSaveTime;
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
                                         Account.SaveCount.ToString() + " from " +
                                        Account.LastSaveTime;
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


        public void OnGUI() {
            if (GUI.Button(new Rect(20,20,100,20),"Save To Cloud")) {
                GoogleCloudSave.Instance.SaveToCloud(Account,cloudFileName,dataSource,conflictResolutionStrategy,OnPlayError);
                debugText.text = "Saving to cloud....";
            }
            if (GUI.Button(new Rect(20,50,100,20),"Load Cloud Save")) {
                GoogleCloudSave.Instance.LoadFromCloud<PlayerAccount>(cloudFileName,dataSource,conflictResolutionStrategy,OnLoadSuccess,OnError);
                debugText.text = "Saving to cloud....";
            }

            // if (GUI.Label(new Rect(200,20,250,200),)) {
            //     
            // }
        }

        private void OnLoadSuccess(PlayerAccount data) {
            Account = data;
        }


        private void OnError(PlayServiceError playerServiceError) {
            Debug.LogWarning($"服务错误：{playerServiceError}");
        }
        //Btn
        // public void OnSaveBtn() {
        //     GoogleCloudSave.Instance.SaveToCloud(OnPlayError);
        //     debugText.text = "Saving to cloud....";
        // }
        //
        // public void OnLoadBtn() {
        //     GoogleCloudSave.Instance.LoadFromCloud(OnPlayError);
        //     debugText.text = "Loading from cloud....";
        // }

        public void OnLoginBtn() {
            debugText.text = "Login....";
            GameServices.Instance.LogIn();
          //  PlayService.Instance.SignIn(OnLoginSuccess, OnLoginFail);
        }

        public void OnLogoutBtn() {
            debugText.text = "Logged out!";
         //   PlayService.Instance.SignOut();
        }

        //CALL BACK
        // private void OnLoginSuccess() {
        //     OnLoadBtn();//登录成功就进行加载
        //     debugText.text = "Successful login! Attempting to load save file";
        // }
        //
        // private void OnLoginFail() {
        //     debugText.text = "Failed to log in";
        // }
    }
}