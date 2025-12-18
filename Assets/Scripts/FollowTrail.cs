using UnityEngine;

public class FollowTrail : MonoBehaviour
{
	private GameObject bola;

	public float distanceX;

	public float distanceY;

	public float distanceZ;

	private void Start()
	{
		bola = GameObject.FindGameObjectWithTag("ball");
	}

	private void Update()
	{
		Transform transform = base.transform;
		Vector3 position = bola.transform.position;
		float x = position.x;
		Vector3 position2 = bola.transform.position;
		float y = position2.y;
		Vector3 position3 = bola.transform.position;
		transform.position = new Vector3(x, y, position3.z);
	}
}
