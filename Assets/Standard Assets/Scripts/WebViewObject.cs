using System;
using UnityEngine;

public class WebViewObject : MonoBehaviour
{
	private Action<string> onJS;

	private Action<string> onError;

	private Action<string> onHttpError;

	private Action<string> onStarted;

	private Action<string> onLoaded;

	private bool visibility;

	private int mMarginLeft;

	private int mMarginTop;

	private int mMarginRight;

	private int mMarginBottom;

	private AndroidJavaObject webView;

	private bool mVisibility;

	private bool mIsKeyboardVisible0;

	private bool mIsKeyboardVisible;

	private float mResumedTimestamp;

	public bool IsKeyboardVisible => mIsKeyboardVisible;

	private void OnApplicationPause(bool paused)
	{
		if (webView != null)
		{
			if (paused)
			{
				webView.Call("SetVisibility", false);
			}
			else
			{
				mResumedTimestamp = Time.realtimeSinceStartup;
			}
		}
	}

	private void Update()
	{
		if (webView != null && mResumedTimestamp != 0f && Time.realtimeSinceStartup - mResumedTimestamp > 0.5f)
		{
			mResumedTimestamp = 0f;
			webView.Call("SetVisibility", mVisibility);
		}
	}

	public void SetKeyboardVisible(string pIsVisible)
	{
		mIsKeyboardVisible = (pIsVisible == "true");
		if (mIsKeyboardVisible != mIsKeyboardVisible0)
		{
			mIsKeyboardVisible0 = mIsKeyboardVisible;
			SetMargins(mMarginLeft, mMarginTop, mMarginRight, mMarginBottom);
		}
	}

	public int AdjustBottomMargin(int bottom)
	{
		if (!mIsKeyboardVisible)
		{
			return bottom;
		}
		int num = 0;
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity").Get<AndroidJavaObject>("mUnityPlayer").Call<AndroidJavaObject>("getView", new object[0]);
			using (AndroidJavaObject androidJavaObject2 = new AndroidJavaObject("android.graphics.Rect"))
			{
				androidJavaObject.Call("getWindowVisibleDisplayFrame", androidJavaObject2);
				num = androidJavaObject.Call<int>("getHeight", new object[0]) - androidJavaObject2.Call<int>("height", new object[0]);
			}
		}
		return (bottom <= num) ? num : bottom;
	}

	public void Init(Action<string> cb = null, bool transparent = false, string ua = "", Action<string> err = null, Action<string> httpErr = null, Action<string> ld = null, bool enableWKWebView = false, Action<string> started = null)
	{
		onJS = cb;
		onError = err;
		onHttpError = httpErr;
		onStarted = started;
		onLoaded = ld;
		webView = new AndroidJavaObject("net.gree.unitywebview.CWebViewPlugin");
		webView.Call("Init", base.name, transparent, ua);
	}

	protected virtual void OnDestroy()
	{
		if (webView != null)
		{
			webView.Call("Destroy");
			webView = null;
		}
	}

	public void SetCenterPositionWithScale(Vector2 center, Vector2 scale)
	{
	}

	public void SetMargins(int left, int top, int right, int bottom)
	{
		if (webView != null)
		{
			mMarginLeft = left;
			mMarginTop = top;
			mMarginRight = right;
			mMarginBottom = bottom;
			webView.Call("SetMargins", left, top, right, AdjustBottomMargin(bottom));
		}
	}

	public void SetVisibility(bool v)
	{
		if (webView != null)
		{
			mVisibility = v;
			webView.Call("SetVisibility", v);
			visibility = v;
		}
	}

	public bool GetVisibility()
	{
		return visibility;
	}

	public void LoadURL(string url)
	{
		if (!string.IsNullOrEmpty(url) && webView != null)
		{
			webView.Call("LoadURL", url);
		}
	}

	public void LoadHTML(string html, string baseUrl)
	{
		if (!string.IsNullOrEmpty(html))
		{
			if (string.IsNullOrEmpty(baseUrl))
			{
				baseUrl = string.Empty;
			}
			if (webView != null)
			{
				webView.Call("LoadHTML", html, baseUrl);
			}
		}
	}

	public void EvaluateJS(string js)
	{
		if (webView != null)
		{
			webView.Call("EvaluateJS", js);
		}
	}

	public int Progress()
	{
		if (webView == null)
		{
			return 0;
		}
		return webView.Get<int>("progress");
	}

	public bool CanGoBack()
	{
		if (webView == null)
		{
			return false;
		}
		return webView.Get<bool>("canGoBack");
	}

	public bool CanGoForward()
	{
		if (webView == null)
		{
			return false;
		}
		return webView.Get<bool>("canGoForward");
	}

	public void GoBack()
	{
		if (webView != null)
		{
			webView.Call("GoBack");
		}
	}

	public void GoForward()
	{
		if (webView != null)
		{
			webView.Call("GoForward");
		}
	}

	public void CallOnError(string error)
	{
		if (onError != null)
		{
			onError(error);
		}
	}

	public void CallOnHttpError(string error)
	{
		if (onHttpError != null)
		{
			onHttpError(error);
		}
	}

	public void CallOnStarted(string url)
	{
		if (onStarted != null)
		{
			onStarted(url);
		}
	}

	public void CallOnLoaded(string url)
	{
		if (onLoaded != null)
		{
			onLoaded(url);
		}
	}

	public void CallFromJS(string message)
	{
		if (onJS != null)
		{
			onJS(message);
		}
	}

	public void AddCustomHeader(string headerKey, string headerValue)
	{
		if (webView != null)
		{
			webView.Call("AddCustomHeader", headerKey, headerValue);
		}
	}

	public string GetCustomHeaderValue(string headerKey)
	{
		if (webView == null)
		{
			return null;
		}
		return webView.Call<string>("GetCustomHeaderValue", new object[1]
		{
			headerKey
		});
	}

	public void RemoveCustomHeader(string headerKey)
	{
		if (webView != null)
		{
			webView.Call("RemoveCustomHeader", headerKey);
		}
	}

	public void ClearCustomHeader()
	{
		if (webView != null)
		{
			webView.Call("ClearCustomHeader");
		}
	}

	public void ClearCookies()
	{
		if (webView != null)
		{
			webView.Call("ClearCookies");
		}
	}
}
