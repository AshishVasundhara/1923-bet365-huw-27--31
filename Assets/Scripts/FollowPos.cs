using UnityEngine;

public class FollowPos : MonoBehaviour
{
	public GameObject personaje;

	public float distanceX;

	public float distanceY;

	public float distanceZ;

	private void Start()
	{
	}

	private void Update()
	{
		Transform transform = base.transform;
		Vector3 position = personaje.transform.position;
		float x = position.x;
		Vector3 position2 = base.transform.position;
		float y = position2.y;
		Vector3 position3 = personaje.transform.position;
		transform.position = new Vector3(x, y, position3.z);
	}
}
