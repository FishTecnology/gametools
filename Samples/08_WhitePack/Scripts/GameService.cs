using System;
using System.Collections.Generic;
using EasyIAP_new.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameService : MonoBehaviour
{
    //GameSavings
    public int _score;
    private int highScore;
    
    private void Awake() {
        DontDestroyOnLoad(gameObject);

        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        
        Advertisements.Instance.Initialize();
        IAPManager.Instance.InitializeIAPManager(InitComplete);
        GameServices.Instance.LogIn(LoginResult);
        CrossPromo.Instance.Initialize(Complete);
        GleyNotifications.Initialize();
        
        Advertisements.Instance.ShowBanner(BannerPosition.BOTTOM);
        
    }

    private void Start() {
      GameServices.Instance.GetPlayerScore(LeaderboardNames.L1, OnGetPlayerScore);
    }

    private void OnGetPlayerScore(long score) {
        highScore =(int) score;
    }

    private void Complete(bool arg0, string arg1) {
        throw new NotImplementedException();
    }

    private void LoginResult(bool arg0) {
        throw new NotImplementedException();
    }

    private void InitComplete(EasyIAP_new.Scripts.IAPOperationStatus status, string message, List<StoreProcut_ID> allProducts) {
        if (status== EasyIAP_new.Scripts.IAPOperationStatus.Success)
        {
            for(int i=0;i<allProducts.Count;i++)
            {
                if(allProducts[i].productName == "RemoveAds")
                {
                    if(allProducts[i].Active==true)
                    {
                        //remove the ads from game
                        Advertisements.Instance.RemoveAds(true);
                    }
                }
            }
        }
    }
    
    
    //---UI Call Backs
    public void OnWatchAdsBtn() {
        Advertisements.Instance.ShowRewardedVideo(OnWatchAdsComplete);
    }

    private void OnWatchAdsComplete(bool complete, string msg) {
       
    }

    public void OnPlayBtn() {
        Debug.Log("Play Games");
    }

    public void OnBtn_Leaderboard() {
        GameServices.Instance.ShowLeaderboadsUI();
    }

    public void OnBtn_Achivement() {
        GameServices.Instance.ShowAchievementsUI();
    }

    public void OnBtn_RemoveAds() {
        IAPManager.Instance.BuyProduct(123126,OnRemoveAdsBought);//设置位于Lilytec的IAP中
    }

    public void OnBtn_Reward() {
        Debug.Log("get Reward");
    }
    
    private void OnRemoveAdsBought(EasyIAP_new.Scripts.IAPOperationStatus arg0, string arg1, StoreProcut_ID arg2) {
        throw new NotImplementedException();
    }
    
    
    public UnityAction OnGameOver;
    public void GameOver() {
        Debug.Log("Game Over!"); 
        if (_score > highScore)//Hiscore
        {
            //本局游戏结束，如果得分大于0，显示上传分数panel
          //  SaveScorePanel.SetActive(true);
          Debug.Log("分数为:"+_score+"游戏结束，将上传数据");
          GameServices.Instance.SubmitScore(_score,LeaderboardNames.L1,OnSubmitScore);
        }
        else
        {
            //否则直接显示排行榜
          //  ShowRankPanel();
          //  ShowLeaderBoard();
          GameServices.Instance.ShowLeaderboadsUI();
        }
        Advertisements.Instance.ShowInterstitial();
                
        SceneManager.LoadScene(0);
        OnGameOver?.Invoke();
    }

    private void OnSubmitScore(bool success, GameServicesError err) {
        if (success) {
           
        }
        else {
            Debug.LogWarning("未能上传分数:"+err);
        }
    }
}
