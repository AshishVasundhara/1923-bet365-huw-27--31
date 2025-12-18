////using AudienceNetwork;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

//[RequireComponent(typeof(CanvasRenderer))]
//[RequireComponent(typeof(RectTransform))]
//public class NativeAdScene : MonoBehaviour
//{
//	//private NativeAd nativeAd;

//	[Header("Text:")]
//	public Text advertiserName;

//	public Text socialContext;

//	public Text body;

//	public Text sponsored;

//	public Text status;

//	[Header("Images:")]
//	public GameObject mediaView;

//	public GameObject iconImage;

//	[Header("Buttons:")]
//	public Button callToActionButton;

//	//[Header("Ad Choices:")]
//	//public AdChoices adChoices;

//	private void Awake()
//	{
//		Log("Native ad ready to load.");
//	}

//	private void OnDestroy()
//	{
//		//if ((bool)nativeAd)
//		//{
//		//	nativeAd.Dispose();
//		//}
//		UnityEngine.Debug.Log("NativeAdTest was destroyed!");
//	}

//	public void LoadAd()
//	{
//        /*
//		if (nativeAd != null)
//		{
//			nativeAd.Dispose();
//		}
//		nativeAd = new NativeAd("YOUR_PLACEMENT_ID");
//		nativeAd.RegisterGameObject(base.gameObject);
//		nativeAd.NativeAdDidLoad = delegate
//		{
//			nativeAd.RegisterGameObjectsForInteraction((RectTransform)mediaView.transform, (RectTransform)callToActionButton.transform, (RectTransform)iconImage.transform);
//			Log("Native ad loaded.");
//			adChoices.SetAd(nativeAd);
//			advertiserName.text = nativeAd.AdvertiserName;
//			socialContext.text = nativeAd.SocialContext;
//			body.text = nativeAd.Body;
//			sponsored.text = nativeAd.SponsoredTranslation;
//			callToActionButton.GetComponentInChildren<Text>().text = nativeAd.CallToAction;
//		};
//		nativeAd.NativeAdDidDownloadMedia = delegate
//		{
//			Log("Native ad media downloaded");
//		};
//		nativeAd.NativeAdDidFailWithError = delegate(string error)
//		{
//			Log("Native ad failed to load with error: " + error);
//		};
//		nativeAd.NativeAdWillLogImpression = delegate
//		{
//			Log("Native ad logged impression.");
//		};
//		nativeAd.NativeAdDidClick = delegate
//		{
//			Log("Native ad clicked.");
//		};
//		nativeAd.LoadAd();
//		Log("Native ad loading...");*/
//	}

//	private void Log(string s)
//	{
//		status.text = s;
//		UnityEngine.Debug.Log(s);
//	}

//	public void NextScene()
//	{
//		SceneManager.LoadScene("NativeBannerAdScene");
//	}
//}
