using UnityEngine;

public class Publico : MonoBehaviour
{
	private Texture2D sp1;

	private Texture2D sp2;

	private int frameActual;

	private void Start()
	{
		sp1 = Resources.Load<Texture2D>("Frame 1 actualizado");
		sp2 = Resources.Load<Texture2D>("Frame 2 actualizado");
		InvokeRepeating("cambioFrames", 0.3f, 0.3f);
	}

	private void cambioFrames()
	{
		if (frameActual == 0)
		{
			frameActual = 1;
			GetComponent<Renderer>().material.mainTexture = sp1;
		}
		else
		{
			frameActual = 0;
			GetComponent<Renderer>().material.mainTexture = sp2;
		}
	}
}
