using UnityEngine;

public class JugadorMotionScript : MonoBehaviour
{
	private Vector3 touchPosition;

	private void FixedUpdate()
	{
		if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
		{
			Vector3 mousePosition = UnityEngine.Input.mousePosition;
			if (mousePosition.y > (float)(Screen.height / 6))
			{
				Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
				if (mousePosition2.y < (float)(Screen.height - Screen.height / 3))
				{
					touchPosition = UnityEngine.Input.mousePosition;
				}
			}
		}
		if (!Input.GetMouseButton(0) && !Input.GetMouseButton(1))
		{
			return;
		}
		Vector3 mousePosition3 = UnityEngine.Input.mousePosition;
		if (mousePosition3.y > (float)(Screen.height / 6))
		{
			Vector3 mousePosition4 = UnityEngine.Input.mousePosition;
			if (mousePosition4.y < (float)(Screen.height - Screen.height / 3))
			{
				float x = touchPosition.x;
				Vector3 mousePosition5 = UnityEngine.Input.mousePosition;
				float d = x - mousePosition5.x;
				base.transform.Rotate(Vector3.up * d * 1f);
				touchPosition = UnityEngine.Input.mousePosition;
			}
		}
	}
}
