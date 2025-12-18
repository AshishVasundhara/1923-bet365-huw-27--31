using UnityEngine;

public class PersonajeEstiloScript : MonoBehaviour
{
	public GameObject pelo1;

	public GameObject pelo2;

	public GameObject pelo3;

	public GameObject pelo4;

	public GameObject Skin;

	public GameObject Camiseta;

	public Material[] skinMaterials;

	public Material[] ropaMaterials;

	private void Start()
	{
		compruebaEquipado();
	}

	public void compruebaEquipado()
	{
		pelo1.SetActive(value: false);
		pelo2.SetActive(value: false);
		pelo3.SetActive(value: false);
		pelo4.SetActive(value: false);
		int @int = PlayerPrefs.GetInt("skinActual", 0);
		int int2 = PlayerPrefs.GetInt("hairActual", 0);
		int int3 = PlayerPrefs.GetInt("ropaActual", 0);
		Skin.GetComponent<Renderer>().material = skinMaterials[@int];
		Camiseta.GetComponent<Renderer>().material = ropaMaterials[int3];
		switch (int2)
		{
		case 1:
			break;
		case 0:
			pelo1.SetActive(value: true);
			break;
		case 2:
			pelo2.SetActive(value: true);
			break;
		case 3:
			pelo3.SetActive(value: true);
			break;
		case 4:
			pelo4.SetActive(value: true);
			break;
		}
	}
}
