using UnityEngine;
using UnityEngine.UI;

public class palpitaBoton : MonoBehaviour
{
	public Button botRopa;

	private int i;

	private void Start()
	{
		InvokeRepeating("Palpita", 0.5f, 0.5f);
	}

	private void Palpita()
	{
		if (i == 0)
		{
			i = 1;
			Sprite sprite = Resources.Load<Sprite>("ropa_on");
			botRopa.image.sprite = sprite;
		}
		else
		{
			i = 0;
			Sprite sprite2 = Resources.Load<Sprite>("ropa_off");
			botRopa.image.sprite = sprite2;
		}
	}
}
