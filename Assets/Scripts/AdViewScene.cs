////using AudienceNetwork;
//using UnityEngine;
//using UnityEngine.SceneManagement;
//using UnityEngine.UI;

//public class AdViewScene : MonoBehaviour
//{
//	//private AdView adView;

//	//private AdPosition currentAdViewPosition;

//	private ScreenOrientation currentScreenOrientation;

//	public Text statusLabel;

//	private void OnDestroy()
//	{
//		//if ((bool)adView)
//		//{
//		//	adView.Dispose();
//		//}
//		//UnityEngine.Debug.Log("AdViewTest was destroyed!");
//	}

//	public void LoadBanner()
//	{
//		//if ((bool)adView)
//		//{
//		//	adView.Dispose();
//		//}
//		statusLabel.text = "Loading Banner...";
//		//adView = new AdView("YOUR_PLACEMENT_ID", AdSize.BANNER_HEIGHT_50);
//		//adView.Register(base.gameObject);
//		//currentAdViewPosition = AdPosition.CUSTOM;
//		//adView.AdViewDidLoad = delegate
//		//{
//		//	currentScreenOrientation = Screen.orientation;
//		//	UnityEngine.Debug.Log("Banner loaded.");
//		//	adView.Show(100.0);
//		//	statusLabel.text = "Banner loaded";
//		//};
//	//	adView.AdViewDidFailWithError = delegate(string error)
//	//	{
//	//		UnityEngine.Debug.Log("Banner failed to load with error: " + error);
//	//		statusLabel.text = "Banner failed to load with error: " + error;
//	//	};
//	////	adView.AdViewWillLogImpression = delegate
//	//	{
//		//	UnityEngine.Debug.Log("Banner logged impression.");
//		//	statusLabel.text = "Banner logged impression.";
//	//	};
//	//	adView.AdViewDidClick = delegate
//	//	{
//	//		UnityEngine.Debug.Log("Banner clicked.");
//	//		statusLabel.text = "Banner clicked.";
//	//	};
//	//	adView.LoadAd();
//	}

//	public void NextScene()
//	{
//		SceneManager.LoadScene("RewardedVideoAdScene");
//	}

//	public void ChangePosition()
//	{
//		//switch (currentAdViewPosition)
//		//{
//	//	case AdPosition.TOP:
//		//	setAdViewPosition(AdPosition.BOTTOM);
//		//	break;
//	//	case AdPosition.BOTTOM:
//		//	setAdViewPosition(AdPosition.CUSTOM);
//		//	break;
//	//	case AdPosition.CUSTOM:
//		//	setAdViewPosition(AdPosition.TOP);
//		//	break;
//		//}
//	}

//	private void OnRectTransformDimensionsChange()
//	{
//	//	if ((bool)adView && Screen.orientation != currentScreenOrientation)
//	//{
//	//		setAdViewPosition(currentAdViewPosition);
//	//		currentScreenOrientation = Screen.orientation;
//	//	}
//	}
//    /*
//	private void setAdViewPosition(AdPosition adPosition)
//	{
//		switch (adPosition)
//		{
//		case AdPosition.TOP:
//			adView.Show(AdPosition.TOP);
//			currentAdViewPosition = AdPosition.TOP;
//			break;
//		case AdPosition.BOTTOM:
//			adView.Show(AdPosition.BOTTOM);
//			currentAdViewPosition = AdPosition.BOTTOM;
//			break;
//		case AdPosition.CUSTOM:
//			adView.Show(100.0);
//			currentAdViewPosition = AdPosition.CUSTOM;
//			break;
//		}
//	}*/
//}
