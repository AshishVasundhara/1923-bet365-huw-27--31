//using AudienceNetwork;
//using AudienceNetwork.Utility;
//using GoogleMobileAds.Api;
//using System;
//using System.Collections;
//using System.IO;
//using UnityEngine;
//using UnityEngine.SceneManagement;
/*
public class AdsController : MonoBehaviour
{
	public static AdsController instance;

	private int[] cascadaInters;

	private int[] cascadaBanners;

	private string[] redesNombres;

	private int numRedes;

	private bool PRIMERACARGACOMPLETA;

	private string AndroidBannerID = CommonADS.ANDROIDBannerID;

	private string AndroidInterstitialID = CommonADS.ANDROIDInterstitialID;

	private string FaceAndroidBannerID = CommonADS.ANDROIDFacebookBannerID;

	private string FaceAndroidInterstitialID = CommonADS.ANDROIDFacebookInterstitialID;

	//private AdView adView;

	//private AudienceNetwork.InterstitialAd interstitialAd;

	private bool isLoaded;

	private bool didClose;

	private DeviceOrientation currentDeviceOrientation;

	//private AudienceNetwork.AdPosition currentAdViewPosition;

	private bool bannerFaceCargado;

	private BannerView bannerView;

	private GoogleMobileAds.Api.InterstitialAd interstitial;

	private AdRequest request;

	private bool bannerAdmobCargado;

	private DateTime currentDate;

	private DateTime oldDate;

	private string lanzamientoAnterior;

	private string Url;

	private WebViewObject webViewObject;

	private bool publiShowing;

	[Header("GUI")]
	public Texture XButtonTexture;

	public GUISkin myGUI;

	private bool isBanner;

	public bool isLandscapeApp;

	private bool showingNuestroInter;

	private bool EscenaConBanner;

	private void Awake()
	{
		currentDeviceOrientation = Input.deviceOrientation;
		if (instance == null)
		{
			instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			SceneManager.activeSceneChanged += OnSceneChanged;
		}
		else if (instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void HideOnViewChanged(bool hide)
	{
		bool flag = false;
		HideBannerEscena();
		CancelInvoke("HideBannerEscena");
		if (hide)
		{
			EscenaConBanner = false;
			InvokeRepeating("HideBannerEscena", 0f, 0.1f);
		}
		else
		{
			EscenaConBanner = true;
			ShowBanner(redesNombres[cascadaBanners[0]]);
		}
	}

	private void OnSceneChanged(Scene previousScene, Scene newScene)
	{
		if (SceneManager.GetActiveScene().buildIndex > 0)
		{
			ActualizaRedes();
		}
		bool flag = false;
		HideBannerEscena();
		CancelInvoke("HideBannerEscena");
		for (int i = 0; i < CommonADS.EscenasSinBanner.Length; i++)
		{
			if (SceneManager.GetActiveScene().name == CommonADS.EscenasSinBanner[i])
			{
				flag = true;
			}
		}
		if (flag)
		{
			EscenaConBanner = false;
			InvokeRepeating("HideBannerEscena", 0f, 0.1f);
		}
		else
		{
			EscenaConBanner = true;
			ShowBanner(redesNombres[cascadaBanners[0]]);
		}
	}

	private void Start()
	{
		StartCoroutine(PrimerLanzamiento(1f));
		StartCoroutine(HabilitaPubli(5f));
	}

	private IEnumerator HabilitaPubli(float time)
	{
		yield return new WaitForSeconds(time);
		PRIMERACARGACOMPLETA = true;
	}

	private IEnumerator PrimerLanzamiento(float time)
	{
		yield return new WaitForSeconds(time);
		numRedes = GetJSON.instance.getNumRedes();
		cascadaInters = new int[numRedes];
		cascadaBanners = new int[numRedes];
		redesNombres = new string[numRedes];
		cascadaInters = GetJSON.instance.getCascadaInter();
		cascadaBanners = GetJSON.instance.getCascadaBanner();
		redesNombres = GetJSON.instance.getRedesNombres();
		if (PlayerPrefs.GetInt("publicidad", 0) != 1)
		{
			request = new AdRequest.Builder().Build();
		}
		LoadAdmobInterstitial();
		LoadFacebookInterstitial();
	}

	private void ActualizaRedes()
	{
		numRedes = GetJSON.instance.getNumRedes();
		cascadaInters = new int[numRedes];
		cascadaBanners = new int[numRedes];
		redesNombres = new string[numRedes];
		cascadaInters = GetJSON.instance.getCascadaInter();
		cascadaBanners = GetJSON.instance.getCascadaBanner();
		redesNombres = GetJSON.instance.getRedesNombres();
	}

	private void LoadIntersNormal()
	{
		LoadAdmobInterstitial();
		LoadFacebookInterstitial();
	}

	private void ShowInterstitialAdsInScene(string RedInterAux)
	{
		if (RedInterAux == null)
		{
			return;
		}
		if (!(RedInterAux == "Facebook"))
		{
			if (!(RedInterAux == "Admob"))
			{
				if (RedInterAux == "Nuestra")
				{
					PlayerPrefs.SetString("timespan", DateTime.Now.ToBinary().ToString());
					LaunchNuestroInter();
					LoadIntersNormal();
				}
			}
			else if (interstitial.IsLoaded())
			{
				PlayerPrefs.SetString("timespan", DateTime.Now.ToBinary().ToString());
				interstitial.Show();
				LoadIntersNormal();
			}
			else
			{
				InterNoCargado("Admob");
			}
		}
		else if (isLoaded)
		{
			//interstitialAd.Show();
			isLoaded = false;
		}
		else
		{
			InterNoCargado("Facebook");
		}
	}

	private void InterNoCargado(string nombreRedInterAux)
	{
		string a = redesNombres[cascadaInters[0]];
		string a2 = redesNombres[cascadaInters[1]];
		if (string.Equals(a, nombreRedInterAux))
		{
			ShowInterstitialAdsInScene(redesNombres[cascadaInters[1]]);
		}
		else if (string.Equals(a2, nombreRedInterAux))
		{
			ShowInterstitialAdsInScene(redesNombres[cascadaInters[2]]);
		}
	}

	public void ShowInterstitialAds()
	{
		if (!PRIMERACARGACOMPLETA)
		{
			return;
		}
		bool flag = false;
		if (PlayerPrefs.GetInt("publicidad", 0) != 1 && Application.internetReachability != 0)
		{
			lanzamientoAnterior = PlayerPrefs.GetString("timespan", string.Empty);
			if (lanzamientoAnterior == string.Empty)
			{
				PlayerPrefs.SetString("timespan", DateTime.Now.ToBinary().ToString());
				flag = true;
			}
			long dateData = Convert.ToInt64(PlayerPrefs.GetString("timespan"));
			oldDate = DateTime.FromBinary(dateData);
			currentDate = DateTime.Now;
			int num = (int)currentDate.Subtract(oldDate).TotalSeconds;
			if (num > CommonADS.tiempoEntreInters || flag)
			{
				ShowInterstitialAdsInScene(redesNombres[cascadaInters[0]]);
			}
		}
	}

	private void ShowBanner(string RedBannerToShow)
	{
		if (!PRIMERACARGACOMPLETA || RedBannerToShow == null)
		{
			return;
		}
		if (!(RedBannerToShow == "Facebook"))
		{
			if (!(RedBannerToShow == "Admob"))
			{
				if (RedBannerToShow == "Nuestra")
				{
					LaunchNuestroBanner();
				}
			}
			else if (bannerAdmobCargado)
			{
				bannerView.Show();
			}
			else
			{
				RequestAdmobBanner();
			}
		}
		else if (bannerFaceCargado)
		{
			//adView.Show(AdUtility.height() - 50.0);
			//currentAdViewPosition = AudienceNetwork.AdPosition.BOTTOM;
		}
		else
		{
			RequestFacebookBanner();
		}
	}

	private void HideBannerEscena()
	{
		if (bannerView != null)
		{
			bannerView.Hide();
		}
		//if ((bool)adView)
		//{
			//adView.Show(AdUtility.height());
			//currentAdViewPosition = AudienceNetwork.AdPosition.CUSTOM;
		//}
		if (webViewObject != null && isBanner)
		{
			UnityEngine.Object.Destroy(webViewObject);
		}
	}

	private void BannerNoCargado(string nombreRedBannerAux)
	{
		string a = redesNombres[cascadaBanners[0]];
		string a2 = redesNombres[cascadaBanners[1]];
		if (string.Equals(a, nombreRedBannerAux))
		{
			ShowBanner(redesNombres[cascadaBanners[1]]);
		}
		else if (string.Equals(a2, nombreRedBannerAux))
		{
			ShowBanner(redesNombres[cascadaBanners[2]]);
		}
	}

	private void RequestFacebookBanner()
	{
		string faceAndroidBannerID = FaceAndroidBannerID;
		//if ((bool)adView)
		//{
		//	adView.Dispose();
		//}
		//adView = new AdView(faceAndroidBannerID, AudienceNetwork.AdSize.BANNER_HEIGHT_50);
		//adView.Register(base.gameObject);
		//currentAdViewPosition = AudienceNetwork.AdPosition.BOTTOM;
        /*
		adView.AdViewDidLoad = delegate
		{
			UnityEngine.Debug.Log("Banner loaded.");
			bannerFaceCargado = true;
			if (EscenaConBanner)
			{
				adView.Show(AdUtility.height() - 50.0);
			}
		};
		adView.AdViewDidFailWithError = delegate(string error)
		{
			UnityEngine.Debug.Log("Banner failed to load with error: " + error);
			bannerFaceCargado = false;
			BannerNoCargado("Facebook");
		};
		adView.AdViewWillLogImpression = delegate
		{
			UnityEngine.Debug.Log("Banner logged impression.");
		};
		adView.AdViewDidClick = delegate
		{
			UnityEngine.Debug.Log("Banner clicked.");
		};
		adView.LoadAd();
	}

	private void LoadFacebookInterstitial()
	{
		string faceAndroidInterstitialID = FaceAndroidInterstitialID;
		/*interstitialAd = new AudienceNetwork.InterstitialAd(faceAndroidInterstitialID);
		interstitialAd.Register(base.gameObject);
		interstitialAd.InterstitialAdDidLoad = delegate
		{
			UnityEngine.Debug.Log("Interstitial ad loaded.");
			isLoaded = true;
			didClose = false;
		};
		interstitialAd.InterstitialAdDidFailWithError = delegate(string error)
		{
			UnityEngine.Debug.Log("Interstitial ad failed to load with error: " + error);
		};
		interstitialAd.InterstitialAdWillLogImpression = delegate
		{
			UnityEngine.Debug.Log("Interstitial ad logged impression.");
		};
		interstitialAd.InterstitialAdDidClick = delegate
		{
			UnityEngine.Debug.Log("Interstitial ad clicked.");
		};
		interstitialAd.interstitialAdDidClose = delegate
		{
			UnityEngine.Debug.Log("Interstitial ad did close.");
			didClose = true;
			if (interstitialAd != null)
			{
				interstitialAd.Dispose();
			}
			LoadIntersNormal();
		};
		interstitialAd.interstitialAdActivityDestroyed = delegate
		{
			if (!didClose)
			{
				UnityEngine.Debug.Log("Interstitial activity destroyed without being closed first.");
				UnityEngine.Debug.Log("Game should resume.");
			}
		};
		interstitialAd.LoadAd();
	}

	private void RequestAdmobBanner()
	{
		string androidBannerID = AndroidBannerID;
		bannerView = new BannerView(androidBannerID, GoogleMobileAds.Api.AdSize.SmartBanner, GoogleMobileAds.Api.AdPosition.Bottom);
		bannerView.OnAdLoaded += HandleOnAdmobBannerAdLoaded;
		bannerView.OnAdFailedToLoad += HandleOnAdmobBannerAdFailedToLoad;
		bannerView.LoadAd(request);
	}

	public void HandleOnAdmobBannerAdLoaded(object sender, EventArgs args)
	{
		bannerAdmobCargado = true;
		if (EscenaConBanner)
		{
			bannerView.Show();
		}
	}

	public void HandleOnAdmobBannerAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		bannerAdmobCargado = false;
		BannerNoCargado("Admob");
		//MonoBehaviour.print("BANNER HandleFailedToReceiveAd event received with message: " + args.Message);
	}

	private void LoadAdmobInterstitial()
	{
		string androidInterstitialID = AndroidInterstitialID;
		interstitial = new GoogleMobileAds.Api.InterstitialAd(androidInterstitialID);
		interstitial.OnAdLoaded += HandleOnAdmobInterAdLoaded;
		interstitial.OnAdFailedToLoad += HandleOnAdmobInterAdFailedToLoad;
		interstitial.LoadAd(request);
	}

	public void HandleOnAdmobInterAdLoaded(object sender, EventArgs args)
	{
	}

	public void HandleOnAdmobInterAdFailedToLoad(object sender, AdFailedToLoadEventArgs args)
	{
		//MonoBehaviour.print("INTER HandleFailedToReceiveAd event received with message: " + args.Message);
	}

	private void LaunchNuestroBanner()
	{
		isBanner = true;
		Url = GetJSON.instance.getBanner();
		StartCoroutine("StartWebView");
	}

	public void LaunchNuestroInter()
	{
		isBanner = false;
		Url = GetJSON.instance.getInterstitial();
		StartCoroutine("StartWebView");
		string oldValue = "https://intelectivaapp.com.es/publi/htmls/";
		string text = Url.Replace(oldValue, string.Empty);
		string str = text.Replace(".", "_");
		string textAnalitics = "inter_mostrado-" + str;
		//FaceBookEventsScript.instance.Publi(textAnalitics, 1);
	}

	private void NuestroInterClickado()
	{
		string oldValue = "https://intelectivaapp.com.es/publi/htmls/";
		string text = Url.Replace(oldValue, string.Empty);
		string str = text.Replace(".", "_");
		string textAnalitics = "click_inter-" + str;
		//FaceBookEventsScript.instance.Publi(textAnalitics, 1);
	}

	private IEnumerator StartWebView()
	{
		if (webViewObject != null)
		{
			UnityEngine.Object.Destroy(webViewObject);
		}
		webViewObject = new GameObject("WebViewObject").AddComponent<WebViewObject>();
		webViewObject.Init(delegate(string msg)
		{
			UnityEngine.Debug.Log($"CallFromJS[{msg}]");
			webViewObject.EvaluateJS("Unity.call('ua=' + navigator.userAgent)");
			webViewObject.EvaluateJS("document.body.addEventListener('click',function() {\n                                                                                                    Unity.call('clicked');\n                                                                                              });");
			webViewObject.EvaluateJS("window.addEventListener('load', function() {   window.addEventListener('click', function() {       Unity.call('clicked');   }, false);}, false);");
			if (msg == "clicked" && !showingNuestroInter)
			{
				showingNuestroInter = true;
				NuestroInterClickado();
			}
		}, transparent: false, string.Empty, delegate(string msg)
		{
			UnityEngine.Debug.Log($"CallOnError[{msg}]");
		}, null, delegate(string msg)
		{
			UnityEngine.Debug.Log($"CallOnLoaded[{msg}]");
			webViewObject.EvaluateJS("Unity.call('ua=' + navigator.userAgent)");
		}, enableWKWebView: true);
		if (isBanner)
		{
			int num = Screen.height / 14;
			int num2 = num * 320 / 50;
			int num3 = (Screen.width - num2) / 2;
			webViewObject.SetMargins(num3, Screen.height - num, num3, 0);
		}
		else if (isLandscapeApp)
		{
			Screen.orientation = ScreenOrientation.Portrait;
			webViewObject.SetMargins(0, Screen.width / 16, 0, 0);
		}
		else
		{
			webViewObject.SetMargins(0, Screen.height / 16, 0, 0);
		}
		webViewObject.SetVisibility(v: true);
		if (Url.StartsWith("http"))
		{
			webViewObject.LoadURL(Url.Replace(" ", "%20"));
		}
		else
		{
			string[] exts = new string[3]
			{
				".jpg",
				".js",
				".html"
			};
			string[] array = exts;
			foreach (string ext in array)
			{
				string url = Url.Replace(".html", ext);
				string src = Path.Combine(Application.streamingAssetsPath, url);
				string dst = Path.Combine(Application.persistentDataPath, url);
				byte[] result;
				if (src.Contains("://"))
				{
					WWW www = new WWW(src);
					yield return www;
					result = www.bytes;
				}
				else
				{
					result = File.ReadAllBytes(src);
				}
				File.WriteAllBytes(dst, result);
				if (ext == ".html")
				{
					webViewObject.LoadURL("file://" + dst.Replace(" ", "%20"));
					break;
				}
			}
		}
		publiShowing = true;
	}

	private void OnGUI()
	{
		if (isBanner)
		{
			return;
		}
		GUI.skin = myGUI;
		if (!publiShowing)
		{
			return;
		}
		if (isLandscapeApp)
		{
			Screen.orientation = ScreenOrientation.Portrait;
		}
		GUI.Box(new Rect(0f, 0f, Screen.width, Screen.height / 16), string.Empty);
		if (GUI.Button(new Rect(Screen.width - Screen.height / 16, 0f, Screen.height / 16, Screen.height / 16), XButtonTexture))
		{
			if (isLandscapeApp)
			{
				Screen.orientation = ScreenOrientation.LandscapeLeft;
			}
			if (webViewObject != null)
			{
				showingNuestroInter = false;
				UnityEngine.Object.Destroy(webViewObject);
			}
			publiShowing = false;
		}
	}
}
*/