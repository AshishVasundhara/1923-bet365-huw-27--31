//using AudienceNetwork;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
[RequireComponent(typeof(RectTransform))]
public class NativeBannerAdScene : MonoBehaviour
{
	//private NativeBannerAd nativeBannerAd;

	[Header("Text:")]
	public Text advertiserName;

	public Text sponsored;

	public Text status;

	[Header("Images:")]
	public GameObject iconImage;

	[Header("Buttons:")]
	public Button callToActionButton;

	//[Header("Ad Choices:")]
	//public AdChoices adChoices;

	private void Awake()
	{
		Log("Native banner ad ready to load.");
	}

	private void OnDestroy()
	{
		//if ((bool)nativeBannerAd)
		//{
		//	nativeBannerAd.Dispose();
		//}
		UnityEngine.Debug.Log("NativeBannerAdTest was destroyed!");
	}

	public void LoadAd()
	{
		//if (nativeBannerAd != null)
		//{
		//	nativeBannerAd.Dispose();
		//}
		//nativeBannerAd = new NativeBannerAd("YOUR_PLACEMENT_ID");
		//nativeBannerAd.RegisterGameObject(base.gameObject);
        /*
		nativeBannerAd.NativeAdDidLoad = delegate
		{
			nativeBannerAd.RegisterGameObjectsForInteraction((RectTransform)iconImage.transform, (RectTransform)callToActionButton.transform);
			Log("Native banner ad loaded.");
			adChoices.SetAd(nativeBannerAd);
			advertiserName.text = nativeBannerAd.AdvertiserName;
			sponsored.text = nativeBannerAd.SponsoredTranslation;
			callToActionButton.GetComponentInChildren<Text>().text = nativeBannerAd.CallToAction;
		};
		nativeBannerAd.NativeAdDidDownloadMedia = delegate
		{
			Log("Native banner ad media downloaded");
		};
		nativeBannerAd.NativeAdDidFailWithError = delegate(string error)
		{
			Log("Native banner ad failed to load with error: " + error);
		};
		nativeBannerAd.NativeAdWillLogImpression = delegate
		{
			Log("Native banner ad logged impression.");
		};
		nativeBannerAd.NativeAdDidClick = delegate
		{
			Log("Native banner ad clicked.");
		};
		nativeBannerAd.LoadAd();
		Log("Native banner ad loading...");*/
	}

	private void Log(string s)
	{
		status.text = s;
		UnityEngine.Debug.Log(s);
	}

	public void NextScene()
	{
		SceneManager.LoadScene("InterstitialAdScene");
	}
}
