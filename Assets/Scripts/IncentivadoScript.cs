//using GoogleMobileAds.Api;
using System;
using UnityEngine;
using UnityEngine.UI;

public class IncentivadoScript : MonoBehaviour
{
    //private RewardBasedVideoAd rewardBasedVideo;

    private Button botonGetCoins;

    public Text saldoMonedasText;

    //private string ADMOBincentivadoID;

    private void premioDeIncentivado()
    {
        int @int = PlayerPrefs.GetInt("Coins");
        @int += 100;
        PlayerPrefs.SetInt("Coins", @int);
        saldoMonedasText.text = @int + string.Empty;
    }

    private void Start()
    {
        //ADMOBincentivadoID = CommonADS.ANDROIDIncentivadoID;
        botonGetCoins = base.gameObject.GetComponent<Button>();
        RequestRewardBasedVideo();
        botonGetCoins.interactable = false;
    }

    private void RequestRewardBasedVideo()
    {

        UnityEngine.Debug.Log("Vansito message: RequestRewardVideo");
        /*if (rewardBasedVideo == null)
		{
			string aDMOBincentivadoID = ADMOBincentivadoID;
			rewardBasedVideo = RewardBasedVideoAd.Instance;
			rewardBasedVideo.LoadAd(new AdRequest.Builder().Build(), aDMOBincentivadoID);
			rewardBasedVideo.OnAdLoaded += HandleOnAdLoaded;
			rewardBasedVideo.OnAdFailedToLoad += HandleOnAdFailedToLoad;
			rewardBasedVideo.OnAdStarted += HandleOnAdStarted;
			rewardBasedVideo.OnAdRewarded += HandleOnAdRewarded;
			rewardBasedVideo.OnAdClosed += HandleOnAdClosed;
			rewardBasedVideo.OnAdLeavingApplication += HandleOnAdLeavingApplication;
		}
		else
		{
			string aDMOBincentivadoID2 = ADMOBincentivadoID;
			rewardBasedVideo.LoadAd(new AdRequest.Builder().Build(), aDMOBincentivadoID2);
		}*/
    }

    //public void HandleOnAdLoaded(object sender, EventArgs args)
    //{
    //	UnityEngine.Debug.Log("Vansito message: HandleOnAdLoaded");
    //	botonGetCoins.interactable = true;
    //	UnityEngine.Debug.Log("Vansito message: true en HandleOnAdLoaded");
    //}
    /*
	public void HandleOnAdFailedToLoad(object sender, EventArgs args)
	{
		UnityEngine.Debug.Log("Vansito message: HandleOnAdFailedToLoad");
		RequestRewardBasedVideo();
	}

	public void HandleOnAdStarted(object sender, EventArgs args)
	{
		UnityEngine.Debug.Log("Vansito message: HandleOnAdStarted");
	}

	public void HandleOnAdClosed(object sender, EventArgs args)
	{
		UnityEngine.Debug.Log("Vansito message: HandleOnAdClosed");
		botonGetCoins.interactable = false;
		RequestRewardBasedVideo();
	}

	public void HandleOnAdRewarded(object sender, EventArgs args)
	{
		premioDeIncentivado();
	}
    */

    //public void HandleOnAdLeavingApplication(object sender, EventArgs args)
    //{
    //	UnityEngine.Debug.Log("Vansito message: HandleOnAdLeavingApplication");
    //}

    //private void ShowRewardBasedAd()
    //{
    //	if (rewardBasedVideo.IsLoaded())
    //	{
    //		UnityEngine.Debug.Log("Vansito message: El video esta loaded asi que muestra");
    //		rewardBasedVideo.Show();
    //	}
    //	else
    //	{
    //		UnityEngine.Debug.Log("Vansito message: El video NO esta loaded");
    //		RequestRewardBasedVideo();
    //	}
    //}

    public void botonClickGetPremio()
    {
        //ShowRewardBasedAd();
    }
}
