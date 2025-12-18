using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SwipeControl : MonoBehaviour
{
	private Vector3 fp;

	private Vector3 lp;

	private float dragDistance;

	public float power;

	private Vector3 footballPos;

	private float factor = 50f;

	private Vector3 oppKickDir;

	private bool returned = true;

	public Rigidbody rb;

	public bool triggered;

	public List<Vector2> arrayOfpos;

	private Vector2 touchPosReal;

	private bool cronoLanzado;

	private bool returnBallLanzado;

	public Animator tiradorAnimation;

	public Animator porteroAnimation;

	public GameObject porteria;

	private bool swipeBloqueado;

	public GameObject barraPuntos;

	private int puntos;

	private int tiros = 10;

	public Text numTirosText;

	public Text monedasTotalesText;

	private int monedasTotales;

	public GameObject panelPartidaGanada;

	public GameObject panelPartidaPerdida;

	public Image imagenGanado;

	private bool GolMarcado;

	private int widthGol;

	public GameObject tutorial;

	public AudioSource chut;

	public AudioSource palo;

	public AudioSource gol;

	public AudioSource click;

	public AudioSource monedas;

	public AudioSource efectoFin;

	private int nivel;

	private int nivelTotal;

	private int[] arrayOfIntsRecibido;

	public Image[] estrellas;

	private bool swipeLanzado;

	public Button botHome;

	public Text nivelActualText;

	public Text nivelActualText2;

	public GameObject[] posicionesRandom;

	private GameObject Entorno;

	//public Admobs admob;
	private void Start()
	{
		Entorno = GameObject.FindGameObjectWithTag("Entorno");
		if (PlayerPrefs.GetInt("volume", 1) == 0)
		{
			AudioListener.volume = 0f;
		}
		nivel = PlayerPrefs.GetInt("nivel", 1);
		nivelActualText.text = "Level " + nivel;
		nivelActualText2.text = "Level " + nivel;
		nivelTotal = PlayerPrefs.GetInt("nivelTotal", 0);
		arrayOfIntsRecibido = new int[60];
		arrayOfIntsRecibido = PlayerPrefsX.GetIntArray("EstrellasArray");
		monedasTotalesText.text = string.Empty + PlayerPrefs.GetInt("monedasTotales", 0);
		monedasTotales = PlayerPrefs.GetInt("monedasTotales", 0);
		factor = power;
		arrayOfpos = new List<Vector2>();
		rb = GetComponent<Rigidbody>();
		Time.timeScale = 1f;
		dragDistance = Screen.height / 100;
		Physics.gravity = new Vector3(0f, -20f, 0f);
		footballPos = base.transform.position;
		tiradorAnimation.speed = 1f;
		tiradorAnimation.Play("previoChut");
		cargaInicial();
	}

	private void Update()
	{
		if (returned)
		{
			playerLogic();
		}
		if (GolMarcado && widthGol < 600)
		{
			widthGol += 25;
			imagenGanado.rectTransform.sizeDelta = new Vector2(widthGol, widthGol);
		}
	}

	public void actualizaPuntos()
	{
		if (puntos > 0 && puntos < 7)
		{
			UnityEngine.Debug.Log("Jodeer");
			float num = 40 + (puntos - 1) * 30;
			float num2 = 50 + (puntos - 1) * 70;
			UnityEngine.Debug.Log("X: " + num);
			UnityEngine.Debug.Log("W: " + num2);
			Image component = barraPuntos.transform.parent.GetChild(4).gameObject.GetComponent<Image>();
			if (puntos == 2)
			{
				component.sprite = Resources.Load<Sprite>("1_stars");
			}
			else if (puntos == 4)
			{
				component.sprite = Resources.Load<Sprite>("2_stars");
			}
			else if (puntos == 6)
			{
				component.sprite = Resources.Load<Sprite>("3_stars");
			}
			RectTransform component2 = barraPuntos.GetComponent<RectTransform>();
			float x = num;
			Vector2 anchoredPosition = barraPuntos.GetComponent<RectTransform>().anchoredPosition;
			component2.anchoredPosition = new Vector2(x, anchoredPosition.y);
			barraPuntos.GetComponent<RectTransform>().sizeDelta = new Vector2(num2, barraPuntos.GetComponent<RectTransform>().rect.height);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.tag == "palo")
		{
			palo.Play();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "izq")
		{
			porteroAnimation.speed = 1.5f;
			porteroAnimation.Play("izqAbajo");
		}
		else if (other.gameObject.tag == "der")
		{
			porteroAnimation.speed = 1.5f;
			porteroAnimation.Play("derAbajo");
		}
		else if (other.gameObject.tag == "GoalLine")
		{
			monedasTotales += 50;
			PlayerPrefs.SetInt("monedasTotales", monedasTotales);
			monedasTotalesText.text = string.Empty + monedasTotales;
			monedas.Play();
			puntos++;
			GolMarcado = true;
			gol.Play();
			actualizaPuntos();
		}
	}

	private void playerLogic()
	{
		if (swipeBloqueado)
		{
			return;
		}
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch touch = touches[i];
			Vector2 position = touch.position;
			float x = position.x * 1200f / (float)Screen.width;
			Vector2 position2 = touch.position;
			touchPosReal = new Vector2(x, position2.y * 1600f / (float)Screen.height);
			if (touch.phase == TouchPhase.Moved && touch.deltaPosition.magnitude > 20f)
			{
				swipeLanzado = true;
				if (!cronoLanzado)
				{
					chut.Play();
					StartCoroutine(lanzarCrono());
					tiradorAnimation.Play("chut");
					GameObject obj = UnityEngine.Object.Instantiate(Resources.Load("Trail"), base.transform.position, base.transform.rotation) as GameObject;
					UnityEngine.Object.Destroy(obj, 1.5f);
				}
				arrayOfpos.Add(new Vector2(touchPosReal.x - 600f, touchPosReal.y - 800f));

				if(arrayOfpos.Count>1)
				movContinuo();
			}
			if (touch.phase == TouchPhase.Ended && swipeLanzado)
			{
				swipeLanzado = false;
				tutorial.SetActive(value: false);
				if (!returnBallLanzado)
				{
					arrayOfpos.Clear();
					returned = false;
					swipeBloqueado = true;
					StartCoroutine(ReturnBall());
				}
			}
		}
	}

	private void movContinuo()
	{
		List<Vector2> list = new List<Vector2>(arrayOfpos);

		//Debug.Log("List Count" + list.Count);

		Vector2 vector = list[list.Count - 2];
		float x = vector.x;
		Vector2 vector2 = list[list.Count - 2];
		fp = new Vector3(x, vector2.y, 0f);
		Vector2 vector3 = list[list.Count - 1];
		float x2 = vector3.x;
		Vector2 vector4 = list[list.Count - 1];
		lp = new Vector3(x2, vector4.y, 0f);
		if (Mathf.Abs(lp.x - fp.x) > dragDistance || Mathf.Abs(lp.y - fp.y) > dragDistance)
		{
			float num = (lp.x - fp.x) / (float)Screen.height * factor;
			float num2 = (lp.y - fp.y) / (float)Screen.height * factor;
			float num3 = Mathf.Max(num, num2);
			rb.AddForce(new Vector3(num, num2 * 0.7f, num3 * 1.5f) * power, ForceMode.Acceleration);
		}
	}

	private IEnumerator lanzarCrono()
	{
		cronoLanzado = true;
		yield return new WaitForSeconds(0.8f);
		swipeBloqueado = true;
		cronoLanzado = false;
		if (!returnBallLanzado)
		{
			arrayOfpos.Clear();
			returned = false;
			StartCoroutine(ReturnBall());
		}
	}

	private IEnumerator ReturnBall()
	{
		if (tiros > 1)
		{
			if (SceneManager.GetActiveScene().name == "Training")
			{
				numTirosText.text = string.Empty + puntos;
			}
			else
			{
				tiros--;
				numTirosText.text = string.Empty + tiros;
			}
			GameObject camZoomAux = UnityEngine.Object.Instantiate(Resources.Load("Camera")) as GameObject;
			UnityEngine.Object.Destroy(camZoomAux, 2f);
			returnBallLanzado = true;
			yield return new WaitForSeconds(2f);
			GolMarcado = false;
			swipeBloqueado = false;
			returnBallLanzado = false;
			rb.velocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
			base.transform.position = footballPos;
			if (SceneManager.GetActiveScene().name == "Training")
			{
				int num = UnityEngine.Random.Range(0, posicionesRandom.Length);
				Entorno.transform.position = posicionesRandom[num].transform.position;
				Entorno.transform.rotation = posicionesRandom[num].transform.rotation;
			}
			returned = true;
			triggered = false;
			tiradorAnimation.speed = 1f;
			tiradorAnimation.Play("previoChut");
			porteroAnimation.speed = 1f;
			porteroAnimation.Play("IDLE");
			widthGol = 0;
			imagenGanado.rectTransform.sizeDelta = new Vector2(widthGol, widthGol);
		}
		else
		{
			numTirosText.text = string.Empty + 0;
			StartCoroutine(compruebaPartida());
		}
	}

	private IEnumerator compruebaPartida()
	{
		yield return new WaitForSeconds(2.5f);
		string nivelnom = "000";
		if (nivel < 10)
		{
			nivelnom = "00" + nivel;
		}
		else if (nivel < 100)
		{
			nivelnom = "0" + nivel;
		}
		if (puntos >= 2)
		{
			PartidaGanada();
			//FaceBookEventsScript.instance.NivelFinalizado(nivelnom + " Nivel Ganado", 1);
		}
		else
		{
			PartidaPerdida();
			//FaceBookEventsScript.instance.NivelFinalizado(nivelnom + " Nivel Fallado", 1);
		}
	}

	private void PartidaGanada()
	{
		imagenGanado.enabled = false;
		widthGol = 0;
		imagenGanado.rectTransform.sizeDelta = new Vector2(widthGol, widthGol);
		if (!efectoFin.isPlaying)
		{
			efectoFin.Play();
		}
		botHome.interactable = false;
		UnityEngine.Debug.Log("Putolunes Se ha ganado la partida");
		UnityEngine.Debug.Log("Putolunes Puntos Totales: " + puntos);
		Sprite sprite = Resources.Load<Sprite>("estrella_on");
		if (puntos < 4)
		{
			UnityEngine.Debug.Log("Putolunes 1 estrella");
			estrellas[0].sprite = sprite;
			if (arrayOfIntsRecibido[nivel - 1] < 1)
			{
				arrayOfIntsRecibido[nivel - 1] = 1;
				PlayerPrefsX.SetIntArray("EstrellasArray", arrayOfIntsRecibido);
			}
		}
		else if (puntos < 6)
		{
			UnityEngine.Debug.Log("Putolunes 2 estrella");
			estrellas[0].sprite = sprite;
			estrellas[1].sprite = sprite;
			if (arrayOfIntsRecibido[nivel - 1] < 2)
			{
				arrayOfIntsRecibido[nivel - 1] = 2;
				PlayerPrefsX.SetIntArray("EstrellasArray", arrayOfIntsRecibido);
			}
		}
		else
		{
			UnityEngine.Debug.Log("Putolunes 3 estrella");
			estrellas[0].sprite = sprite;
			estrellas[1].sprite = sprite;
			estrellas[2].sprite = sprite;
			if (arrayOfIntsRecibido[nivel - 1] < 3)
			{
				arrayOfIntsRecibido[nivel - 1] = 3;
				PlayerPrefsX.SetIntArray("EstrellasArray", arrayOfIntsRecibido);
			}
		}
		if (nivel + 1 > nivelTotal)
		{
			UnityEngine.Debug.Log("Putolunes nivel alcanxado: " + (nivel + 1));
			PlayerPrefs.SetInt("nivelTotal", nivel + 1);
		}
		panelPartidaGanada.SetActive(value: true);
	}

	private void PartidaPerdida()
	{
		imagenGanado.enabled = false;
		if (!efectoFin.isPlaying)
		{
			efectoFin.Play();
		}
		widthGol = 0;
		imagenGanado.rectTransform.sizeDelta = new Vector2(widthGol, widthGol);
		botHome.interactable = false;
		panelPartidaPerdida.SetActive(value: true);
	}

	private void cargaInicial()
	{
		swipeBloqueado = false;
		returnBallLanzado = false;
		rb.velocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		base.transform.position = footballPos;
		returned = true;
		triggered = false;
		porteroAnimation.speed = 1f;
		porteroAnimation.Play("IDLE");
	}

	private IEnumerator DelayAdd()
	{
		yield return new WaitForSeconds(0.2f);
		oppKickDir = new Vector3(UnityEngine.Random.Range(-4f, 4f), UnityEngine.Random.Range(5f, 10f), UnityEngine.Random.Range(6f, 12f));
		rb.AddForce(oppKickDir, ForceMode.Impulse);
	}

	public void nextLevel()
	{
		click.Play();
		int num = nivel + 1;
		PlayerPrefs.SetInt("nivel", num);
		SceneManager.LoadScene("GameScene " + num);
		//AdsController.instance.ShowInterstitialAds();
		//admob = GameObject.FindObjectOfType<Admobs>();
		//admob.ShowAds();
	}

	public void restart()
	{
		click.Play();
		//AdsController.instance.ShowInterstitialAds();
		//admob = GameObject.FindObjectOfType<Admobs>();
		//admob.ShowAds();
		SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
	}

	public void home()
	{
		click.Play();
		//AdsController.instance.ShowInterstitialAds();
		//admob = GameObject.FindObjectOfType<Admobs>();
		//admob.ShowAds();
		SceneManager.LoadScene("Assets/Scenes/Splash.unity");
	}
}
