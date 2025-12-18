//using GoogleMobileAds.Api;
//using System;
//using UnityEngine;
//using UnityEngine.UI;

//public class NewIncentivadoScript : MonoBehaviour
//{
//	private Button botonGetCoins;

//	public Text saldoMonedasText;

//	//private RewardBasedVideoAd rewardBasedVideo;

//	private void premioDeIncentivado()
//	{
//	}

//	private void Update()
//	{
//		//if (rewardBasedVideo.IsLoaded())
//		//{
//		//	botonGetCoins.interactable = true;
//		//}
//		//else
//		//{
//			botonGetCoins.interactable = false;
//		//}
//	}

//	public void Start()
//	{
//		//rewardBasedVideo = RewardBasedVideoAd.Instance;
//		//rewardBasedVideo.OnAdLoaded += HandleRewardBasedVideoLoaded;
//		//rewardBasedVideo.OnAdFailedToLoad += HandleRewardBasedVideoFailedToLoad;
//		//rewardBasedVideo.OnAdOpening += HandleRewardBasedVideoOpened;
//		//rewardBasedVideo.OnAdStarted += HandleRewardBasedVideoStarted;
//		//rewardBasedVideo.OnAdRewarded += HandleRewardBasedVideoRewarded;
//		//rewardBasedVideo.OnAdClosed += HandleRewardBasedVideoClosed;
//		//rewardBasedVideo.OnAdLeavingApplication += HandleRewardBasedVideoLeftApplication;
//		RequestRewardBasedVideo();
//		botonGetCoins = base.gameObject.GetComponent<Button>();
//	}

//	private void RequestRewardBasedVideo()
//	{
//		string aNDROIDIncentivadoID = CommonADS.ANDROIDIncentivadoID;
//		AdRequest request = new AdRequest.Builder().Build();
//		//rewardBasedVideo.LoadAd(request, aNDROIDIncentivadoID);
//	}

//	public void HandleRewardBasedVideoLoaded(object sender, EventArgs args)
//	{
//	}

//	public void HandleRewardBasedVideoFailedToLoad(object sender, AdFailedToLoadEventArgs args)
//	{
//		//MonoBehaviour.print("HandleRewardBasedVideoFailedToLoad event received with message: " + args.Message);
//	}

//	public void HandleRewardBasedVideoOpened(object sender, EventArgs args)
//	{
//	}

//	public void HandleRewardBasedVideoStarted(object sender, EventArgs args)
//	{
//	}

//	public void HandleRewardBasedVideoClosed(object sender, EventArgs args)
//	{
//		RequestRewardBasedVideo();
//	}

//	public void HandleRewardBasedVideoRewarded(object sender, Reward args)
//	{
//		premioDeIncentivado();
//	}

//	public void HandleRewardBasedVideoLeftApplication(object sender, EventArgs args)
//	{
//	}

//	public void botonClickGetPremio()
//	{
//		//if (rewardBasedVideo.IsLoaded())
//		//{
//		//	rewardBasedVideo.Show();
//		//}
//	}
//}
