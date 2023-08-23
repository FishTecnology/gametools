using System;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using UnityEngine;
using UnityEngine.Serialization;

//https://www.youtube.com/watch?v=jUNgCFRnEII
namespace _Common.GameServeice.CloudSave
{
  
    
    public class PlayService:MonoBehaviour//和GameService一样
    {
        private static PlayService instance;
        public static PlayService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new PlayService();
                }
                return instance;
            }
        }

   

         private void Awake() {
             DontDestroyOnLoad(this.gameObject);
             
            //  PlayGamesClientConfiguration. Builder builder = new PlayGamesClientConfiguration. Builder);
            // // Enables saving game progress
            //  if(enableSaveGame)
            //      builder. EnableSavedGames ();
            //  PlayGamesPlatform.InitializeInstance(builder.Build());
            //  PlayGamesPlatform.DebugLogEnabled = true;
            //  PlayGamesPlatform.Activate();
            
         }

         public void SignIn() {
             SignIn(null,null);
         }

         public void SignIn(Action successCallback = null, Action errorcallback = null) {
             try {
Social.localUser.Authenticate((success => {
    if (success) {
        successCallback?.Invoke();
    }
} ));
             }
             catch (Exception e) {
                 Debug.Log(e);
                errorcallback?.Invoke();
             }
         }

         public void SignOut() {
             // if (Social.localUser.authenticated) {
             //     PlayGamesPlatform.Instance.SignOut;
             //
             // }
         }


         public void ShowAchivement() {
             
         }

         public void PingAchivement(string achivementID, int steps, Action<bool> callback) {
             
         }
         
         //Save Game
       
    }
}