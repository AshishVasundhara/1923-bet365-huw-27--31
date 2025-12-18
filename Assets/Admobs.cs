//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using GoogleMobileAds;
//using GoogleMobileAds.Api;
//using GoogleMobileAds.Common;
//using GoogleMobileAds.Ump.Api;
//using System;
//using UnityEngine.UI;
//using UnityEngine.Events;
//using GoogleMobileAds.Samples;

//public class Admobs : MonoBehaviour
//{
//    public string appid_android;
//    private string banner_adid_android;
//    public string inter_adid_android;
//    public string reward_adid_android;
//    public string appid_ios;
//    private string banner_adid_ios;
//    public string inter_adid_ios;
//    public string reward_adid_ios;
//    public int timerset;
//    private int timer;
//    //public GoogleManager gm;
//    //new
//    //private string _adUnitId;
//    internal static List<string> TestDeviceIds = new List<string>()
//        {
//            AdRequest.TestDeviceSimulator,
//#if UNITY_IPHONE
//            "96e23e80653bb28980d3f40beb58915c",
//#elif UNITY_ANDROID
//            "d347c22f06a8900c"
//#endif
//        };
//    private static bool? _isInitialized;
//    public GoogleMobileAdsConsentController _consentController;
//    private InterstitialAd _interstitialAd;
//    private BannerView _bannerView;
//    private RewardedAd _rewardedAd;
//   // public AdsManager ads;
//    //

///*old
//    private readonly TimeSpan APPOPEN_TIMEOUT = TimeSpan.FromHours(4);
//    private DateTime appOpenExpireTime;
//    private AppOpenAd appOpenAd;
//    public BannerView bannerView;
//    public InterstitialAd interstitialAd;
//    public RewardedAd rewardedAd;
//    private RewardedInterstitialAd rewardedInterstitialAd;
//    private float deltaTime;
//    private bool isShowingAppOpenAd;
//    public UnityEvent OnAdLoadedEvent;
//    public UnityEvent OnAdFailedToLoadEvent;
//    public UnityEvent OnAdOpeningEvent;
//    public UnityEvent OnAdFailedToShowEvent;
//    public UnityEvent OnUserEarnedRewardEvent;
//    public UnityEvent OnAdClosedEvent;
//    public bool showFpsMeter = true;
//    public Text fpsMeter;
//    public Text statusText;
//    */

//    //public RewardedAd rewardedAd;
//    // public InterstitialAd interstitialAd;
//    //public BannerView bannerView;
//    //public BannerView exitDialogAd;
//    //public int coinToAdd = 100;


//    // Use this for initialization
//    public void Start()
//    {
//        // On Android, Unity is paused when displaying interstitial or rewarded video.
//        // This setting makes iOS behave consistently with Android.
//        MobileAds.SetiOSAppPauseOnBackground(true);
//        // When true all events raised by GoogleMobileAds will be raised
//        // on the Unity main thread. The default value is false.
//        MobileAds.RaiseAdEventsOnUnityMainThread = true;
//        // Configure your RequestConfiguration with Child Directed Treatment
//        // and the Test Device Ids.
//        MobileAds.SetRequestConfiguration(new RequestConfiguration
//        {
//            TestDeviceIds = TestDeviceIds
//        });
//        // If we can request ads, we should initialize the Google Mobile Ads Unity plugin.
//        if (_consentController.CanRequestAds)
//        {
//            InitializeGoogleMobileAds();
//        }

//        // Ensures that privacy and consent information is up to date.
//        InitializeGoogleMobileAdsConsent();

//        // Configure TagForChildDirectedTreatment and test device IDs.
//        RequestConfiguration requestConfiguration =
//            new RequestConfiguration.Builder()
//            .SetTagForChildDirectedTreatment(TagForChildDirectedTreatment.Unspecified)
//            .build();
//        // MobileAds.SetRequestConfiguration(requestConfiguration);
//        // Initialize the Google Mobile Ads SDK.
//        //MobileAds.Initialize(HandleInitCompleteAction);

//        // Get singleton reward based video ad reference.
//        //this.rewardedAd = RewardedAd.Instance;
//        // Listen to application foreground / background events.
//        // AppStateEventNotifier.AppStateChanged += OnAppStateChanged;
//        RequestInterstitial();
//        RequestRewardBasedVideo();
//        timer = PlayerPrefs.GetInt("xtimer", timerset);
//       // gm = GameObject.FindObjectOfType<GoogleManager>();
//    }

//    private void InitializeGoogleMobileAdsConsent()
//    {
//        Debug.Log("Google Mobile Ads gathering consent.");

//        _consentController.GatherConsent((string error) =>
//        {
//            if (error != null)
//            {
//                Debug.LogError("Failed to gather consent with error: " +
//                    error);
//            }
//            else
//            {
//                Debug.Log("Google Mobile Ads consent updated: "
//                    + ConsentInformation.ConsentStatus);
//            }

//            if (_consentController.CanRequestAds)
//            {
//                InitializeGoogleMobileAds();
//            }
//        });
//    }

//    private void InitializeGoogleMobileAds()
//    {
//        // The Google Mobile Ads Unity plugin needs to be run only once and before loading any ads.
//        if (_isInitialized.HasValue)
//        {
//            return;
//        }

//        _isInitialized = false;

//        // Initialize the Google Mobile Ads Unity plugin.
//        Debug.Log("Google Mobile Ads Initializing.");
//        MobileAds.Initialize((InitializationStatus initstatus) =>
//        {
//            if (initstatus == null)
//            {
//                Debug.LogError("Google Mobile Ads initialization failed.");
//                _isInitialized = null;
//                return;
//            }

//            // If you use mediation, you can check the status of each adapter.
//            var adapterStatusMap = initstatus.getAdapterStatusMap();
//            if (adapterStatusMap != null)
//            {
//                foreach (var item in adapterStatusMap)
//                {
//                    Debug.Log(string.Format("Adapter {0} is {1}",
//                        item.Key,
//                        item.Value.InitializationState));
//                }
//            }

//            Debug.Log("Google Mobile Ads initialization complete.");
//            _isInitialized = true;
//        });
//    }

//    public void OpenAdInspector()
//    {
//        Debug.Log("Opening ad Inspector.");
//        MobileAds.OpenAdInspector((AdInspectorError error) =>
//        {
//            // If the operation failed, an error is returned.
//            if (error != null)
//            {
//                Debug.Log("Ad Inspector failed to open with error: " + error);
//                return;
//            }

//            Debug.Log("Ad Inspector opened successfully.");
//        });
//    }

//    public void OpenPrivacyOptions()
//    {
//        _consentController.ShowPrivacyOptionsForm((string error) =>
//        {
//            if (error != null)
//            {
//                Debug.LogError("Failed to show consent privacy form with error: " +
//                    error);
//            }
//            else
//            {
//                Debug.Log("Privacy form opened successfully.");
//            }
//        });
//    }

//    //Interestial:

//    public void RequestInterstitial()
//    {
//#if UNITY_ANDROID
//        string _adUnitId = inter_adid_android;
//#elif UNITY_IPHONE
//        string _adUnitId = inter_adid_ios;
//#else
//        string _adUnitId = "unexpected_platform";
//#endif
//        // Clean up the old ad before loading a new one.
//        if (_interstitialAd != null)
//        {
//            DestroyInter();
//        }

//        Debug.Log("Loading interstitial ad.");

//        // Create our request used to load the ad.
//        var adRequest = new AdRequest();

//        // Send the request to load the ad.
//        InterstitialAd.Load(_adUnitId, adRequest, (InterstitialAd ad, LoadAdError error) =>
//        {
//            // If the operation failed with a reason.
//            if (error != null)
//            {
//                Debug.LogError("Interstitial ad failed to load an ad with error : " + error);
//                return;
//            }
//            // If the operation failed for unknown reasons.
//            // This is an unexpected error, please report this bug if it happens.
//            if (ad == null)
//            {
//                Debug.LogError("Unexpected error: Interstitial load event fired with null ad and null error.");
//                return;
//            }

//            // The operation completed successfully.
//            Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());
//            _interstitialAd = ad;

//            // Register to ad events to extend functionality.
//            RegisterEventHandlers(ad);

//            // Inform the UI that the ad is ready.
//           // AdLoadedStatus?.SetActive(true);
//        });
//    }

//    public void ShowAds()
//    {
//        if (_interstitialAd != null && _interstitialAd.CanShowAd())
//        {
//            Debug.Log("Showing interstitial ad.");
            
//            timer -= 1;
//            if (timer <= 0)
//            {
//                _interstitialAd.Show();
                
//                Debug.Log("Showroi");
//                timer = timerset;
//            }
//            else
//            {
//                // timer -= 1;
//            }
//            PlayerPrefs.SetInt("xtimer", timer);
//        }
//        else
//        {
//            Debug.LogError("Interstitial ad is not ready yet.");
//        }

//        // Inform the UI that the ad is not ready.
//      //  AdLoadedStatus?.SetActive(false);
//    }

//    public void DestroyInter()
//    {
//        if (_interstitialAd != null)
//        {
//            Debug.Log("Destroying interstitial ad.");
//            _interstitialAd.Destroy();
//            _interstitialAd = null;
//        }

//        // Inform the UI that the ad is not ready.
//      //  AdLoadedStatus?.SetActive(false);
//    }

//    public void LogResponseInfo()
//    {
//        if (_interstitialAd != null)
//        {
//            var responseInfo = _interstitialAd.GetResponseInfo();
//            UnityEngine.Debug.Log(responseInfo);
//        }
//    }

//    private void RegisterEventHandlers(InterstitialAd ad)
//    {
//        // Raised when the ad is estimated to have earned money.
//        ad.OnAdPaid += (AdValue adValue) =>
//        {
//            Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
//                adValue.Value,
//                adValue.CurrencyCode));
//        };
//        // Raised when an impression is recorded for an ad.
//        ad.OnAdImpressionRecorded += () =>
//        {
            
//            Debug.Log("Interstitial ad recorded an impression.");
//        };
//        // Raised when a click is recorded for an ad.
//        ad.OnAdClicked += () =>
//        {
//            Debug.Log("Interstitial ad was clicked.");
//        };
//        // Raised when an ad opened full screen content.
//        ad.OnAdFullScreenContentOpened += () =>
//        {
//            Debug.Log("Interstitial ad full screen content opened.");
//        };
//        // Raised when the ad closed full screen content.
//        ad.OnAdFullScreenContentClosed += () =>
//        {
//            RequestInterstitial();
//            Debug.Log("Interstitial ad full screen content closed.");
//        };
//        // Raised when the ad failed to open full screen content.
//        ad.OnAdFullScreenContentFailed += (AdError error) =>
//        {
//            Debug.LogError("Interstitial ad failed to open full screen content with error : "
//                + error);
//        };
//    }

//    //Banner:

//    public void RequestBanner()
//    {
//#if UNITY_ANDROID
//        string _adUnitId = banner_adid_android;
//#elif UNITY_IPHONE
//        string _adUnitId = banner_adid_ios;
//#else
//        string _adUnitId = "unexpected_platform";
//#endif

//        Debug.Log("Creating banner view.");

//        // If we already have a banner, destroy the old one.
//        if (_bannerView != null)
//        {
//            DestroyBannerAd();
//        }

//        // Create a 320x50 banner at top of the screen.
//        _bannerView = new BannerView(_adUnitId, AdSize.Banner, AdPosition.Top);
        
//        // Listen to events the banner may raise.
//        ListenToAdEvents();
        
//        Debug.Log("Banner view created.");
//    }

//    public void LoadAd()
//    {
//        // Create an instance of a banner view first.
//        if (_bannerView == null)
//        {
//            RequestBanner();
//        }

//        // Create our request used to load the ad.
//        var adRequest = new AdRequest();

//        // Send the request to load the ad.
//        Debug.Log("Loading banner ad.");
//        _bannerView.LoadAd(adRequest);
//    }

//    public void ShowBanner()
//    {
//        if (_bannerView != null)
//        {
//            Debug.Log("Showing banner view.");
//            _bannerView.Show();
//        }
//    }

//    public void HideBanner()
//    {
       
//        if (_bannerView != null)
//        {
//            Debug.Log("Hiding banner view.");
//            _bannerView.Hide();
//        }
//    }

//    public void DestroyBannerAd()
//    {
//        if (_bannerView != null)
//        {
//            Debug.Log("Destroying banner view.");
//            _bannerView.Destroy();
//            _bannerView = null;
//        }

//        // Inform the UI that the ad is not ready.
//       // AdLoadedStatus?.SetActive(false);
//    }

//    public void LogResponseInfoBanner()
//    {
//        if (_bannerView != null)
//        {
//            var responseInfo = _bannerView.GetResponseInfo();
//            if (responseInfo != null)
//            {
//                UnityEngine.Debug.Log(responseInfo);
//            }
//        }
//    }

//    private void ListenToAdEvents()
//    {
//        // Raised when an ad is loaded into the banner view.
//        _bannerView.OnBannerAdLoaded += () =>
//        {
//            Debug.Log("Banner view loaded an ad with response : "
//                + _bannerView.GetResponseInfo());

//            // Inform the UI that the ad is ready.
//          //  AdLoadedStatus?.SetActive(true);
//        };
//        // Raised when an ad fails to load into the banner view.
//        _bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
//        {
//            Debug.LogError("Banner view failed to load an ad with error : " + error);
//        };
//        // Raised when the ad is estimated to have earned money.
//        _bannerView.OnAdPaid += (AdValue adValue) =>
//        {
//            Debug.Log(String.Format("Banner view paid {0} {1}.",
//                adValue.Value,
//                adValue.CurrencyCode));
//        };
//        // Raised when an impression is recorded for an ad.
//        _bannerView.OnAdImpressionRecorded += () =>
//        {
//            Debug.Log("Banner view recorded an impression.");
//        };
//        // Raised when a click is recorded for an ad.
//        _bannerView.OnAdClicked += () =>
//        {
//            Debug.Log("Banner view was clicked.");
//        };
//        // Raised when an ad opened full screen content.
//        _bannerView.OnAdFullScreenContentOpened += () =>
//        {
//            Debug.Log("Banner view full screen content opened.");
//        };
//        // Raised when the ad closed full screen content.
//        _bannerView.OnAdFullScreenContentClosed += () =>
//        {
//            Debug.Log("Banner view full screen content closed.");
//        };
//    }

//    //Reward:

//    public void RequestRewardBasedVideo()
//    {
//#if UNITY_ANDROID
//        string _adUnitId = reward_adid_android;
//#elif UNITY_IPHONE
//        string _adUnitId = reward_adid_ios;
//#else
//        string _adUnitId = "unexpected_platform";
//#endif
//        // Clean up the old ad before loading a new one.
//        if (_rewardedAd != null)
//        {
//            DestroyRewardAd();
//        }

//        Debug.Log("Loading rewarded ad.");

//        // Create our request used to load the ad.
//        var adRequest = new AdRequest();

//        // Send the request to load the ad.
//        RewardedAd.Load(_adUnitId, adRequest, (RewardedAd ad, LoadAdError error) =>
//        {
//            // If the operation failed with a reason.
//            if (error != null)
//            {
//                Debug.LogError("Rewarded ad failed to load an ad with error : " + error);
//                return;
//            }
//            // If the operation failed for unknown reasons.
//            // This is an unexpected error, please report this bug if it happens.
//            if (ad == null)
//            {
//                Debug.LogError("Unexpected error: Rewarded load event fired with null ad and null error.");
//                return;
//            }

//            // The operation completed successfully.
//            Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());
//            _rewardedAd = ad;

//            // Register to ad events to extend functionality.
//            RegisterEventHandlers(ad);

//            // Inform the UI that the ad is ready.
//          //  AdLoadedStatus?.SetActive(true);
//        });
//    }

//    public void RewardShow()
//    {
//        if (_rewardedAd != null && _rewardedAd.CanShowAd())
//        {
//            Debug.Log("Showing rewarded ad.");
//            _rewardedAd.Show((Reward reward) =>
//            {
//                Debug.Log(String.Format("Rewarded ad granted a reward: {0} {1}",
//                                        reward.Amount,
//                                        reward.Type));
//            });
//        }
//        else
//        {
//            Debug.LogError("Rewarded ad is not ready yet.");
//        }

//        // Inform the UI that the ad is not ready.
//      //  AdLoadedStatus?.SetActive(false);
//    }

//    public void DestroyRewardAd()
//    {
//        if (_rewardedAd != null)
//        {
//            Debug.Log("Destroying rewarded ad.");
//            _rewardedAd.Destroy();
//            _rewardedAd = null;
//        }
        
//        // Inform the UI that the ad is not ready.
//        //  AdLoadedStatus?.SetActive(false);
//    }

//    public void LogResponseInfoReward()
//    {
//        if (_rewardedAd != null)
//        {
//            var responseInfo = _rewardedAd.GetResponseInfo();
//            UnityEngine.Debug.Log(responseInfo);
//        }
//    }

//    private void RegisterEventHandlers(RewardedAd ad)
//    {
//        // Raised when the ad is estimated to have earned money.
//        ad.OnAdPaid += (AdValue adValue) =>
//        {
//           // gm.funcAdsReward();
//            Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
//                adValue.Value,
//                adValue.CurrencyCode));
//        };
//        // Raised when an impression is recorded for an ad.
//        ad.OnAdImpressionRecorded += () =>
//        {
//            //ads = GameObject.FindObjectOfType<AdsManager>();
//            // ads.Rewarddone();
//           // GameSave.rewardWatchVideo();
//            Debug.Log("Rewarded ad recorded an impression.");
//        };
//        // Raised when a click is recorded for an ad.
//        ad.OnAdClicked += () =>
//        {
//            Debug.Log("Rewarded ad was clicked.");
//        };
//        // Raised when the ad opened full screen content.
//        ad.OnAdFullScreenContentOpened += () =>
//        {
//            Debug.Log("Rewarded ad full screen content opened.");
//        };
//        // Raised when the ad closed full screen content.
//        ad.OnAdFullScreenContentClosed += () =>
//        {
//            RequestRewardBasedVideo();
//            Debug.Log("Rewarded ad full screen content closed.");
//        };
//        // Raised when the ad failed to open full screen content.
//        ad.OnAdFullScreenContentFailed += (AdError error) =>
//        {
//            Debug.LogError("Rewarded ad failed to open full screen content with error : "
//                + error);
//        };
//    }

//    //old
//    //init handle
//    private void HandleInitCompleteAction(InitializationStatus initstatus)
//    {
//        Debug.Log("Initialization complete.");

//        // Callbacks from GoogleMobileAds are not guaranteed to be called on
//        // the main thread.
//        // In this example we use MobileAdsEventExecutor to schedule these calls on
//        // the next Update() loop.
//        MobileAdsEventExecutor.ExecuteInUpdate(() =>
//        {
//            // statusText.text = "Initialization complete.";
//            RequestInterstitial();
//            RequestRewardBasedVideo();
//        });
//    }

//    private AdRequest CreateAdRequest()
//    {
//        return new AdRequest.Builder()
//            .AddKeyword("unity-admob-sample")
//            .Build();
//    }

   
//    public void OnAppStateChanged(AppState state)
//    {
//        // Display the app open ad when the app is foregrounded.
//        UnityEngine.Debug.Log("App State is " + state);

//        // OnAppStateChanged is not guaranteed to execute on the Unity UI thread.
//        MobileAdsEventExecutor.ExecuteInUpdate(() =>
//        {
//            if (state == AppState.Foreground)
//            {
//               // ShowAppOpenAd();
//            }
//        });
//    }

//    private void PrintStatus(string message)
//    {
//        Debug.Log(message);
//        MobileAdsEventExecutor.ExecuteInUpdate(() =>
//        {
//            //statusText.text = message;
//        });
//    }

//    public void watchVideo(string _key)
//    {
//        //GameSave.WritePlayerPrefebsString("WATCH_VIDEO", _key);
//        //if (UnityAds.unityAds.adsIsReady())
//        //{
//        //	UnityAds.unityAds.ShowRewardedAd();
//        //}
//        //	else if (AdsManager.adsManager.adsIsReady())
//        //{
//        //	AdsManager.adsManager.showRewardVideo();
//        //	}
//        // admob = GameObject.FindObjectOfType<Admobs>();
//        // admob.
//        RewardShow();
//        //else if (_key.Equals("WATCH_TRANSFORM"))
//        //{
//        //	DialogController.ins.showDialogVideoNotReady_Transform();
//        //}
//        //else
//        //{
//        //	DialogController.ins.showDialogVideoNotReady();
//        //}
//    }

//    public void watchVideoPlay(string _key)
//    {
//       // GameSave.WritePlayerPrefebsString("WATCH_VIDEO", _key);
//        //if (UnityAds.unityAds.adsIsReady())
//        //{
//        //	UnityAds.unityAds.ShowRewardedAd();
//        //	Time.timeScale = 0f;
//        //}
//        //else if (AdsManager.adsManager.adsIsReady())
//        //{
//        //	AdsManager.adsManager.showRewardVideo();
//        // admob = GameObject.FindObjectOfType<Admobs>();
//        // admob.
//        RewardShow();
//        Time.timeScale = 0f;
//        //}
//    }

//    public void watchVideoPlayNotKey()
//    {
//        //if (UnityAds.unityAds.adsIsReady())
//        //	{
//        //	UnityAds.unityAds.ShowRewardedAd();
//        //}
//        //else if (AdsManager.adsManager.adsIsReady())
//        //{
//        //	AdsManager.adsManager.showRewardVideo();
//        //}
//        // admob = GameObject.FindObjectOfType<Admobs>();
//        // admob.

//        RewardShow();

//    }

//}
