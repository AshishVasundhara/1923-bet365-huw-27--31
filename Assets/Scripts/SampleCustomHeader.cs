using System;
using UnityEngine;

public class SampleCustomHeader : MonoBehaviour
{
	private const float BUTTON_HEIGHT = 50f;

	private const string CUSTOM_HEADER_KEY_NAME = "custom_timestamp";

	private WebViewObject _webviewObject;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		float num = Screen.height;
		if (GUI.Button(new Rect(0f, num - 50f, Screen.width, 50f), "check for request header"))
		{
			_webviewObject = GameObject.Find("WebViewObject").GetComponent<WebViewObject>();
			_webviewObject.LoadURL("http://httpbin.org/headers");
		}
		num -= 50f;
		if (GUI.Button(new Rect(0f, num - 50f, Screen.width, 50f), "add custom header"))
		{
			_webviewObject = GameObject.Find("WebViewObject").GetComponent<WebViewObject>();
			_webviewObject.AddCustomHeader("custom_timestamp", DateTime.Now.ToString());
		}
		num -= 50f;
		if (GUI.Button(new Rect(0f, num - 50f, Screen.width, 50f), "get custom header"))
		{
			_webviewObject = GameObject.Find("WebViewObject").GetComponent<WebViewObject>();
			UnityEngine.Debug.Log("custom_timestamp is " + _webviewObject.GetCustomHeaderValue("custom_timestamp"));
		}
		num -= 50f;
		if (GUI.Button(new Rect(0f, num - 50f, Screen.width, 50f), "remove custom header"))
		{
			_webviewObject = GameObject.Find("WebViewObject").GetComponent<WebViewObject>();
			_webviewObject.RemoveCustomHeader("custom_timestamp");
		}
		num -= 50f;
		if (GUI.Button(new Rect(0f, num - 50f, Screen.width, 50f), "clear custom header"))
		{
			_webviewObject = GameObject.Find("WebViewObject").GetComponent<WebViewObject>();
			_webviewObject.ClearCustomHeader();
		}
		num -= 50f;
	}
}
