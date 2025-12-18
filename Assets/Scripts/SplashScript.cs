using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScript : MonoBehaviour
{
    public Text monedasTotales;

    public Button botSound;

    public AudioSource click;

    private int nivelTotal;

    public Button[] buttons;

    private float currentOpacity;

    private Sprite mySprite;

    private int[] arrayOfIntsRecibido;

    private void Start()
    {
        int @int = PlayerPrefs.GetInt("InstalacionNueva", 0);
        monedasTotales.text = string.Empty + PlayerPrefs.GetInt("monedasTotales", 0);
        if (@int == 0)
        {
            PlayerPrefs.SetInt("InstalacionNueva", 1);
        }
    }

    private void Awake()
    {
        monedasTotales.text = string.Empty + PlayerPrefs.GetInt("monedasTotales", 0);
        arrayOfIntsRecibido = new int[65];
        arrayOfIntsRecibido = PlayerPrefsX.GetIntArray("EstrellasArray");
        if (arrayOfIntsRecibido.Length == 0)
        {
            int[] array = new int[65];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = 0;
            }
            PlayerPrefsX.SetIntArray("EstrellasArray", array);
            arrayOfIntsRecibido = PlayerPrefsX.GetIntArray("EstrellasArray");
        }
        nivelTotal = PlayerPrefs.GetInt("nivelTotal", 1);
        UnityEngine.Debug.Log("Putolunes Nivel Total " + nivelTotal);
        for (int j = 0; j < nivelTotal; j++)
        {
            buttons[j].interactable = true;
            Color color = buttons[j].image.color;
            Color color2 = buttons[j].image.color;
            currentOpacity = color2.a;
            mySprite = Resources.Load<Sprite>(string.Empty + arrayOfIntsRecibido[j]);
            UnityEngine.Debug.Log("Putolunes estrellas en " + j + " " + arrayOfIntsRecibido[j]);
            buttons[j].image.sprite = mySprite;
            buttons[j].image.color = new Color(color.r, color.g, color.b, currentOpacity);
        }
        if (PlayerPrefs.GetInt("volume", 1) == 0)
        {
            Sprite sprite = Resources.Load<Sprite>("musica_off");
            botSound.image.sprite = sprite;
            AudioListener.volume = 0f;
        }
    }

    //private void Update()
    //{
    //    if (UnityEngine.Input.GetKey(KeyCode.Escape))
    //    {
    //        Debug.Log("Esacape Splash screeen");
    //        Application.Quit();
    //    }
    //}

    public void cargarNivel(int nivelACArgar)
    {
        if (nivelTotal > nivelACArgar - 1)
        {
            click.Play();
            PlayerPrefs.SetInt("nivel", nivelACArgar);
            click.Play();
            SceneManager.LoadScene("GameScene " + nivelACArgar);
        }
    }

    public void StorePulsado()
    {
        click.Play();
        SceneManager.LoadScene("InazumaStore");
    }

    public void trainingPulsado()
    {
        click.Play();
        SceneManager.LoadScene("Training");
    }

    public void Sonido()
    {
        if (PlayerPrefs.GetInt("volume", 1) == 0)
        {
            PlayerPrefs.SetInt("volume", 1);
            Sprite sprite = Resources.Load<Sprite>("musica_on");
            botSound.image.sprite = sprite;
            AudioListener.volume = 1f;
            click.Play();
        }
        else
        {
            PlayerPrefs.SetInt("volume", 0);
            Sprite sprite2 = Resources.Load<Sprite>("musica_off");
            botSound.image.sprite = sprite2;
            AudioListener.volume = 0f;
        }
    }
}
