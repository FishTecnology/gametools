

namespace GleyGameServices
{
    using UnityEngine;
    using UnityEngine.Events;

#if UseGooglePlayGamesPlugin
    using GooglePlayGames.BasicApi;
    using GooglePlayGames;
    using System;
#endif

#if UseGameCenterPlugin
using UnityEngine.SocialPlatforms.GameCenter;
#endif


    public class LogInManager
    {
        bool login = false;
        bool activated = false;

        /// <summary>
        /// Authenticate the user for Android and iOS using Unity Social interface
        /// </summary>
        /// <param name="LoginComplete">callback -> login result</param>
        public void LogiInServices(UnityAction<bool> LoginComplete = null)
        {
            if (activated == false)
            {
#if UseGooglePlayGamesPlugin
                PlayGamesPlatform.Activate();
#endif
                activated = true;
                Debug.Log("Platform start success");
            }
            Social.localUser.Authenticate((bool success,string str) =>
            {
                if (success)
                {
                    login = true;
                    Debug.Log("Authentication successful");
                    
                    string userInfo = "Username: " + Social.localUser.userName +
                                      "\nUser ID: " + Social.localUser.id +
                                      "\nIsUnderage: " + Social.localUser.underage;
                    Debug.Log(userInfo+"Return code:"+str);
                    if (LoginComplete != null)
                    {
                        LoginComplete(true);
                    }
                }
                else
                {
    #if UseGooglePlayGamesPlugin
                        PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication);
    #endif
                    Debug.Log("Authentication failed.return code:"+str);
                    if (LoginComplete != null)
                    {
                        LoginComplete(false);
                    }
                }
            });
        }

        
#if UseGooglePlayGamesPlugin
        private void ProcessAuthentication(SignInStatus status) {
            if (status == SignInStatus.Success) {
                Debug.Log("sign in success");
                // Continue with Play Games Services
            } else {
                Debug.LogWarning($"sign in failed:+{status}");
                // Disable your integration with Play Games Services or show a login button
                // to ask users to sign-in. Clicking it should call
                // PlayGamesPlatform.Instance.ManuallyAuthenticate(ProcessAuthentication).
            }
        }
#endif
//        /// <summary>
//        /// Sign out from Google play
//        /// </summary>
//        internal void LogOut()
//        {
////            login = false;
////#if UseGooglePlayGamesPlugin
////            PlayGamesPlatform.Instance.();
////#endif
//        }

        /// <summary>
        /// check if user is logged in
        /// </summary>
        /// <returns>true of the user is logged in</returns>
        public bool IsLoggedIn()
        {
            return login;
        }
    }
}
