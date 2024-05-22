using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
#if HAS_FACEBOOK_TRACKING
using Facebook.Unity;
using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using Firebase.Extensions;
using SdkService.Components;
using SdkService.Components.Tracking;
#endif
using UnityEngine;

namespace SpaceShip.SDK
{
    public class FacebookSdkManager : MonoBehaviour
    {
        private string Status;
        private string LastResponse;

        /*
        public IEnumerator Init()
        {
            
            Debug.Log("Facebook sdk start init");

            yield return new WaitForEndOfFrame();
            if (FB.IsInitialized)
            {
                FB.ActivateApp();
            }
            else
            {
                //Handle FB.Init
                FB.Init(this.OnInitComplete, this.OnHideUnity);
            }
        }

        private void OnHideUnity(bool isGameShown)
        {
            this.Status = "Success - Check log for details";
            this.LastResponse = string.Format("Success Response: OnHideUnity Called {0}\n", isGameShown);
            Debug.Log("Facebook Is game shown: " + isGameShown);
        }

        private void OnInitComplete()
        {
            this.Status = "Success - Check log for details";
            this.LastResponse = "Success Response: OnInitComplete Called\n";
            string logMessage = string.Format(
                "OnInitCompleteCalled IsLoggedIn='{0}' IsInitialized='{1}'",
                FB.IsLoggedIn,
                FB.IsInitialized);
            Debug.Log(logMessage);
            if (AccessToken.CurrentAccessToken != null)
            {
                Debug.Log($"Facebook Access Token {AccessToken.CurrentAccessToken.ToString()}");
            }
            
            FB.ActivateApp();
            FB.LogAppEvent(
                "facebook_sdk_init_complete",
                null,
                new Dictionary<string, object>()
                {
                    { "token", (AccessToken.CurrentAccessToken?.ToString() ?? "Empty_Token") }
                });
        }

        // Unity will call OnApplicationPause(false) when an app is resumed
// from the background
        void OnApplicationPause(bool pauseStatus)
        {
            // Check the pauseStatus to see if we are in the foreground
            // or background
            if (!pauseStatus)
            {
                //app resume
                if (FB.IsInitialized)
                {
                    FB.ActivateApp();
                }
                else
                {
                    //Handle FB.Init
                    FB.Init(this.OnInitComplete, this.OnHideUnity);
                }
            }
        }*/
    }

    #if HAS_FACEBOOK_TRACKING
    public class FacebookTracking : ITrackingProvider
    {
        private string Status;
        private string LastResponse;

        #region Interface functions

        public void Initialize()
        {
            FB.Init(this.OnInitComplete, this.OnHideUnity);
        }
        
        private void OnHideUnity(bool isGameShown)
        {
            this.Status = "Success - Check log for details";
            this.LastResponse = string.Format("Success Response: OnHideUnity Called {0}\n", isGameShown);
            Debug.Log("Facebook Is game shown: " + isGameShown);
        }

        private void OnInitComplete()
        {
            this.Status = "Success - Check log for details";
            this.LastResponse = "Success Response: OnInitComplete Called\n";
            string logMessage = string.Format(
                "OnInitCompleteCalled IsLoggedIn='{0}' IsInitialized='{1}'",
                FB.IsLoggedIn,
                FB.IsInitialized);
            Debug.Log(logMessage);
            if (AccessToken.CurrentAccessToken != null)
            {
                Debug.Log($"Facebook Access Token {AccessToken.CurrentAccessToken.ToString()}");
            }

            FB.ActivateApp();
            FB.LogAppEvent(
                "facebook_sdk_init_complete",
                null,
                new Dictionary<string, object>()
                {
                    { "token", (AccessToken.CurrentAccessToken?.ToString() ?? "Empty_Token") }
                });
        }

        public void LogEvent(string eventName, Dictionary<string, string> parameters)
        {
            if (FB.IsInitialized && TrackingService.Instance.IsValidTracking)
            {
                var eventParameter = new Parameter[parameters.Count];
                for (int i = 0; i < parameters.Count; i++)
                {
                    eventParameter[i] = new Parameter(parameters.ElementAt(i).Key, parameters.ElementAt(i).Value);
                }
                //send appflyer also send facebook event so remove "af_"
                FB.LogAppEvent(eventName.Replace("af_",""), null, parameters?.ToDictionary(kvp => kvp.Key.Replace("af_",""), kvp => (object)kvp.Value));
            }
            else
            {
                // var eventParameter = new Parameter[parameters.Count];
                // for (int i = 0; i < parameters.Count; i++)
                // {
                //     eventParameter[i] = new Parameter(parameters.ElementAt(i).Key, parameters.ElementAt(i).Value);
                // }
                // listEventCache.Add(new FirebaseTrackingData(eventName, eventParameter));
            }
        }
        #endregion Interface functions

        /*public void PushEventCachedToServer()
        {
            if (listEventCache.Count > 0)
            {
                foreach (var e in listEventCache)
                {
                    e.LogEvent();
                }
            }
        }*/
    }
    #endif
}