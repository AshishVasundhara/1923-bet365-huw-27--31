//using SimpleJSON;
//using System.Collections;
//using UnityEngine;
//using UnityEngine.SceneManagement;

//public class GetJSON : MonoBehaviour
//{
//	private string AndroidAppID = CommonADS.ANDROIDAppID;

//	private string AndroidAppVersion = CommonADS.ANDROIDAppVersion;

//	private string urlRedes;

//	private string urlPubli;

//	private string URL_BASE = "https://intelectivaapp.com.es/publi/";

//	private int numBanners;

//	private int numInters;

//	private int bannerActual;

//	private int interActual;

//	private int numRedes;

//	private string[] redes;

//	private string cascadaBannerSTR;

//	private string cascadaInterSTR;

//	private int[] cascadaBanner;

//	private int[] cascadaInter;

//	private JSONNode myJSON;

//	private JSONNode redesJSON;

//	public static GetJSON instance;

//	private void Awake()
//	{
//		if (instance == null)
//		{
//			instance = this;
//		}
//		else if (instance != this)
//		{
//			UnityEngine.Object.Destroy(base.gameObject);
//		}
//		Object.DontDestroyOnLoad(base.gameObject);
//		SceneManager.activeSceneChanged += OnSceneChanged;
//	}

//	private void OnSceneChanged(Scene a, Scene b)
//	{
//		if (myJSON == null || redesJSON == null)
//		{
//			StartCoroutine("Start");
//		}
//	}

//	private IEnumerator Start()
//	{
//		urlRedes = URL_BASE + "jsons/GP-" + AndroidAppID + "v" + AndroidAppVersion + ".json";
//		urlPubli = URL_BASE + "jsons/anuncios.json";
//		WWW www = new WWW(urlPubli);
//		try
//		{
//			yield return www;
//			string json = www.text;
//			myJSON = JSON.Parse(json);
//			numBanners = myJSON["num_banners"].AsInt;
//			numInters = myJSON["num_inters"].AsInt;
//			bannerActual = 0;
//			interActual = 0;
//		}
//		finally
//		{

//		}
//		WWW www2 = new WWW(urlRedes);
//		try
//		{
//			yield return www2;
//			string json2 = www2.text;
//			redesJSON = JSON.Parse(json2);
//			numRedes = redesJSON["numero_redes"].AsInt;
//			cascadaBannerSTR = redesJSON["general"]["cascada_banner"];
//			cascadaInterSTR = redesJSON["general"]["cascada_inter"];
//			redes = new string[numRedes];
//			cascadaBanner = new int[numRedes];
//			cascadaInter = new int[numRedes];
//			string[] array = new string[numRedes];
//			string[] array2 = new string[numRedes];
//			string[] cascadaBannerAux = cascadaBannerSTR.Split("-"[0]);
//			string[] cascadaInterAux = cascadaInterSTR.Split("-"[0]);
//			for (int i = 0; i < numRedes; i++)
//			{
//				redes[i] = redesJSON["nombre_redes"]["red" + i];
//				cascadaBanner[i] = int.Parse(cascadaBannerAux[i]);
//				cascadaInter[i] = int.Parse(cascadaInterAux[i]);
//			}
//		}
//		finally
//		{

//		}
//	}

//	public string getInterstitial()
//	{
//		string str = myJSON["inters"][interActual.ToString()];
//		interActual++;
//		if (interActual >= numInters)
//		{
//			interActual = 0;
//		}
//		return URL_BASE + "htmls/" + str;
//	}

//	public string getBanner()
//	{
//		string str = myJSON["banners"][bannerActual.ToString()];
//		bannerActual++;
//		if (bannerActual >= numBanners)
//		{
//			bannerActual = 0;
//		}
//		return URL_BASE + "htmls/" + str;
//	}

//	public int getNumRedes()
//	{
//		return numRedes;
//	}

//	public int[] getCascadaBanner()
//	{
//		return cascadaBanner;
//	}

//	public int[] getCascadaInter()
//	{
//		return cascadaInter;
//	}

//	public string[] getRedesNombres()
//	{
//		return redes;
//	}
//}
