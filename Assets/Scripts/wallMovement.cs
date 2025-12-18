using UnityEngine;

public class wallMovement : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		Transform transform = base.transform;
		Vector3 position = base.transform.position;
		float x = position.x;
		float y = 0f - Mathf.PingPong(Time.time * 0.2f, 0.5f) - 0.2f;
		Vector3 position2 = base.transform.position;
		transform.position = new Vector3(x, y, position2.z);
	}
}
