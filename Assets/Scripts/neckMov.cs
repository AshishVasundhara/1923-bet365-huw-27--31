using UnityEngine;

public class neckMov : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		base.transform.localEulerAngles = new Vector3(0f, 0f, 0f - Mathf.PingPong(Time.time * 35f, 40f) + 20f);
	}
}
