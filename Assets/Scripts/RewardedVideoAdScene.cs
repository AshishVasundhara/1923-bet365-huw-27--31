////using AudienceNetwork;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

//public class RewardedVideoAdScene : MonoBehaviour
//{
//	//private RewardedVideoAd rewardedVideoAd;

//	private bool isLoaded;

//	private bool didClose;

//	public Text statusLabel;

//	public void LoadRewardedVideo()
//	{
//		statusLabel.text = "Loading rewardedVideo ad...";
//		//this.rewardedVideoAd = new RewardedVideoAd("YOUR_PLACEMENT_ID");
//		//RewardData rewardData = new RewardData();
//		//rewardData.UserId = "USER_ID";
//		//rewardData.Currency = "REWARD_ID";
//		//RewardedVideoAd rewardedVideoAd = new RewardedVideoAd("YOUR_PLACEMENT_ID", rewardData);
//		//this.rewardedVideoAd.Register(base.gameObject);
//        /*
//		this.rewardedVideoAd.RewardedVideoAdDidLoad = delegate
//		{
//			UnityEngine.Debug.Log("RewardedVideo ad loaded.");
//			isLoaded = true;
//			didClose = false;
//			statusLabel.text = "Ad loaded. Click show to present!";
//		};
//		this.rewardedVideoAd.RewardedVideoAdDidFailWithError = delegate(string error)
//		{
//			UnityEngine.Debug.Log("RewardedVideo ad failed to load with error: " + error);
//			statusLabel.text = "RewardedVideo ad failed to load. Check console for details.";
//		};
//		this.rewardedVideoAd.RewardedVideoAdWillLogImpression = delegate
//		{
//			UnityEngine.Debug.Log("RewardedVideo ad logged impression.");
//		};
//		this.rewardedVideoAd.RewardedVideoAdDidClick = delegate
//		{
//			UnityEngine.Debug.Log("RewardedVideo ad clicked.");
//		};
//		this.rewardedVideoAd.RewardedVideoAdDidSucceed = delegate
//		{
//			UnityEngine.Debug.Log("Rewarded video ad validated by server");
//		};
//		this.rewardedVideoAd.RewardedVideoAdDidFail = delegate
//		{
//			UnityEngine.Debug.Log("Rewarded video ad not validated, or no response from server");
//		};
//		this.rewardedVideoAd.RewardedVideoAdDidClose = delegate
//		{
//			UnityEngine.Debug.Log("Rewarded video ad did close.");
//			didClose = true;
//			if (this.rewardedVideoAd != null)
//			{
//				this.rewardedVideoAd.Dispose();
//			}
//		};
//		this.rewardedVideoAd.rewardedVideoAdActivityDestroyed = delegate
//		{
//			if (!didClose)
//			{
//				UnityEngine.Debug.Log("Rewarded video activity destroyed without being closed first.");
//				UnityEngine.Debug.Log("Game should resume. User should not get a reward.");
//			}
//		};
//		this.rewardedVideoAd.LoadAd();*/
//	}

//	public void ShowRewardedVideo()
//	{
//		if (isLoaded)
//		{
//			//rewardedVideoAd.Show();
//			isLoaded = false;
//			statusLabel.text = string.Empty;
//		}
//		else
//		{
//			statusLabel.text = "Ad not loaded. Click load to request an ad.";
//		}
//	}

//	private void OnDestroy()
//	{
//		//if (rewardedVideoAd != null)
//		//{
//		//	rewardedVideoAd.Dispose();
//		//}
//		UnityEngine.Debug.Log("RewardedVideoAdTest was destroyed!");
//	}

//	public void NextScene()
//	{
//		SceneManager.LoadScene("NativeAdScene");
//	}
//}
