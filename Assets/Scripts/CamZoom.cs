using UnityEngine;

public class CamZoom : MonoBehaviour
{
	private GameObject mainCam;

	private float startTime;

	private float journeyLength;

	private Vector3 finalPos;

	private void Start()
	{
		mainCam = GameObject.FindGameObjectWithTag("MainCamera");
		base.transform.localPosition = mainCam.transform.position;
		Vector3 position = mainCam.transform.position;
		float x = position.x;
		Vector3 position2 = mainCam.transform.position;
		float y = position2.y;
		Vector3 position3 = mainCam.transform.position;
		finalPos = new Vector3(x, y, position3.z + 2f);
		UnityEngine.Object.Destroy(base.gameObject, 2f);
	}

	private void FixedUpdate()
	{
		Transform transform = base.transform;
		Vector3 position = base.transform.position;
		Vector3 position2 = base.transform.position;
		float x = position2.x;
		Vector3 position3 = base.transform.position;
		transform.position = Vector3.Lerp(position, new Vector3(x, position3.y, finalPos.z), 0.04f);
	}
}
