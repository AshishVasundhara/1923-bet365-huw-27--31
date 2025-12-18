using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopController : MonoBehaviour
{
    public GameObject barraSkins;

    public GameObject barraPelos;

    public GameObject barraCamisetas;

    public Scrollbar sb;

    public GameObject pelo1;

    public GameObject pelo2;

    public GameObject pelo3;

    public GameObject pelo4;

    public GameObject Skin;

    public GameObject Camiseta;

    public Material[] skinMaterials;

    public Material[] ropaMaterials;

    private int[] arrayOfSkins;

    private int[] arrayOfRopa;

    private int[] arrayOfHair;

    private int[] arrayPreciosSkins;

    private int[] arrayPreciosRopa;

    private int[] arrayPreciosHair;

    public Button[] buttonsSkins;

    public Button[] buttonsRopa;

    public Button[] buttonsOfHair;

    public Button botSkin;

    public Button botRopa;

    public Button bothair;

    private int skinActual;

    private int hairActual;

    private int ropaActual;

    private int modoTemporal;

    private int itemTemporal;

    private int monedasTotales;

    public Text monedasTotalesText;

    public GameObject comprar;

    public GameObject equipar;

    public Text[] preciosRopa;

    public Text[] preciosPelo;

    public Text[] preciosSkin;

    public AudioSource click;

    public AudioSource compra;

    public AudioSource error;

    //public Admobs admob;
    private void Start()
    {
        comprar.SetActive(value: false);
        equipar.SetActive(value: false);
        monedasTotales = PlayerPrefs.GetInt("monedasTotales", 0);
        actualizaMonedas();
        skinActual = PlayerPrefs.GetInt("skinActual", 0);
        hairActual = PlayerPrefs.GetInt("hairActual", 0);
        ropaActual = PlayerPrefs.GetInt("ropaActual", 0);
        setPrecios();
        arrayOfSkins = new int[4];
        arrayOfRopa = new int[15];
        arrayOfHair = new int[5];
        arrayOfSkins = PlayerPrefsX.GetIntArray("SkinsArray");
        arrayOfRopa = PlayerPrefsX.GetIntArray("RopaArray");
        arrayOfHair = PlayerPrefsX.GetIntArray("HairArray");
        if (arrayOfSkins.Length == 0)
        {
            int[] array = new int[4];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = 0;
            }
            array[0] = 1;
            PlayerPrefsX.SetIntArray("SkinsArray", array);
            arrayOfSkins = PlayerPrefsX.GetIntArray("SkinsArray");
        }
        if (arrayOfRopa.Length == 0)
        {
            int[] array2 = new int[15];
            for (int j = 0; j < array2.Length; j++)
            {
                array2[j] = 0;
            }
            array2[0] = 1;
            PlayerPrefsX.SetIntArray("RopaArray", array2);
            arrayOfRopa = PlayerPrefsX.GetIntArray("RopaArray");
        }
        if (arrayOfHair.Length == 0)
        {
            int[] array3 = new int[5];
            for (int k = 0; k < array3.Length; k++)
            {
                array3[k] = 0;
            }
            array3[0] = 1;
            PlayerPrefsX.SetIntArray("HairArray", array3);
            arrayOfHair = PlayerPrefsX.GetIntArray("HairArray");
        }
        compruebaArrays();
        compruebaEquipado();
        if (PlayerPrefs.GetInt("volume", 1) == 0)
        {
            AudioListener.volume = 0f;
        }
        //AdsController.instance.ShowInterstitialAds();
        //admob = GameObject.FindObjectOfType<Admobs>();
        //admob.ShowAds();
    }

    private void actualizaMonedas()
    {
        PlayerPrefs.SetInt("monedasTotales", monedasTotales);
        monedasTotalesText.text = string.Empty + monedasTotales;
    }

    private void setPrecios()
    {
        arrayPreciosSkins = new int[4];
        arrayPreciosRopa = new int[15];
        arrayPreciosHair = new int[5];
        for (int i = 0; i < 4; i++)
        {
            arrayPreciosSkins[i] = 0;
        }
        for (int j = 0; j < 15; j++)
        {
            arrayPreciosRopa[j] = 0;
        }
        for (int k = 0; k < 5; k++)
        {
            arrayPreciosHair[k] = 0;
        }
        arrayPreciosSkins[0] = 800;
        arrayPreciosSkins[1] = 800;
        arrayPreciosSkins[2] = 800;
        arrayPreciosSkins[3] = 800;
        arrayPreciosRopa[0] = 1200;
        arrayPreciosRopa[1] = 1200;
        arrayPreciosRopa[2] = 1200;
        arrayPreciosRopa[3] = 1200;
        arrayPreciosRopa[4] = 1200;
        arrayPreciosRopa[5] = 1200;
        arrayPreciosRopa[6] = 1200;
        arrayPreciosRopa[7] = 1200;
        arrayPreciosRopa[8] = 1200;
        arrayPreciosRopa[9] = 1200;
        arrayPreciosRopa[10] = 1200;
        arrayPreciosRopa[11] = 1200;
        arrayPreciosRopa[12] = 1200;
        arrayPreciosRopa[13] = 1200;
        arrayPreciosRopa[14] = 1200;
        arrayPreciosHair[0] = 3000;
        arrayPreciosHair[1] = 1000;
        arrayPreciosHair[2] = 2000;
        arrayPreciosHair[3] = 3000;
        arrayPreciosHair[4] = 4000;
        for (int l = 0; l < 4; l++)
        {
            preciosSkin[l].text = string.Empty + arrayPreciosSkins[l];
        }
        for (int m = 0; m < 5; m++)
        {
            preciosPelo[m].text = string.Empty + arrayPreciosHair[m];
        }
        for (int n = 0; n < 15; n++)
        {
            preciosRopa[n].text = string.Empty + arrayPreciosRopa[n];
        }
    }

    private void compruebaArrays()
    {
        for (int i = 0; i < arrayOfSkins.Length; i++)
        {
            if (arrayOfSkins[i] != 0)
            {
                preciosSkin[i].gameObject.SetActive(value: false);
                Color color = buttonsSkins[i].image.color;
                buttonsSkins[i].image.color = new Color(color.r, color.g, color.b, 1f);
            }
            for (int j = 0; j < arrayOfRopa.Length; j++)
            {
                if (arrayOfRopa[j] != 0)
                {
                    preciosRopa[j].gameObject.SetActive(value: false);
                    Color color2 = buttonsRopa[j].image.color;
                    buttonsRopa[j].image.color = new Color(color2.r, color2.g, color2.b, 1f);
                }
            }
            for (int k = 0; k < arrayOfHair.Length; k++)
            {
                if (arrayOfHair[k] != 0)
                {
                    preciosPelo[k].gameObject.SetActive(value: false);
                    Color color3 = buttonsOfHair[k].image.color;
                    buttonsOfHair[k].image.color = new Color(color3.r, color3.g, color3.b, 1f);
                }
            }
        }
    }

    //private void Update()
    //{
    //    if (UnityEngine.Input.GetKey(KeyCode.Escape))
    //    {
    //        Debug.Log(" Escape Shop Controller");
    //        SceneManager.LoadScene("Splash");
    //    }
    //}

    private void desactivaBarras()
    {
        Sprite sprite = Resources.Load<Sprite>("cuerpo_off");
        botSkin.image.sprite = sprite;
        Sprite sprite2 = Resources.Load<Sprite>("pelo_off");
        bothair.image.sprite = sprite2;
        Sprite sprite3 = Resources.Load<Sprite>("ropa_off");
        botRopa.image.sprite = sprite3;
        barraSkins.SetActive(value: false);
        barraPelos.SetActive(value: false);
        barraCamisetas.SetActive(value: false);
        compruebaEquipado();
    }

    private void desactivaPelos()
    {
        pelo1.SetActive(value: false);
        pelo2.SetActive(value: false);
        pelo3.SetActive(value: false);
        pelo4.SetActive(value: false);
    }

    public void botonSkinsPulsado()
    {
        click.Play();
        desactivaBarras();
        barraSkins.SetActive(value: true);
        modoTemporal = 0;
        Sprite sprite = Resources.Load<Sprite>("cuerpo_on");
        botSkin.image.sprite = sprite;
    }

    public void botonPelosPulsado()
    {
        click.Play();
        desactivaBarras();
        barraPelos.SetActive(value: true);
        modoTemporal = 1;
        Sprite sprite = Resources.Load<Sprite>("pelo_on");
        bothair.image.sprite = sprite;
    }

    public void botonCamisteasPulsado()
    {
        click.Play();
        desactivaBarras();
        barraCamisetas.SetActive(value: true);
        sb.value = 0f;
        modoTemporal = 2;
        Sprite sprite = Resources.Load<Sprite>("ropa_on");
        botRopa.image.sprite = sprite;
    }

    public void comprarPulsado()
    {
        if (modoTemporal == 0)
        {
            if (monedasTotales >= arrayPreciosSkins[itemTemporal])
            {
                compra.Play();
                comprar.SetActive(value: false);
                equipar.SetActive(value: true);
                monedasTotales -= arrayPreciosSkins[itemTemporal];
                actualizaMonedas();
                Skin.GetComponent<Renderer>().material = skinMaterials[itemTemporal];
                arrayOfSkins[itemTemporal] = 1;
                PlayerPrefsX.SetIntArray("SkinsArray", arrayOfSkins);
                compruebaArrays();
                equiparPulsado();
            }
            else
            {
                error.Play();
            }
        }
        else if (modoTemporal == 1)
        {
            if (monedasTotales >= arrayPreciosHair[itemTemporal])
            {
                compra.Play();
                comprar.SetActive(value: false);
                equipar.SetActive(value: true);
                monedasTotales -= arrayPreciosHair[itemTemporal];
                actualizaMonedas();
                desactivaPelos();
                switch (itemTemporal)
                {
                    case 1:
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
                arrayOfHair[itemTemporal] = 1;
                PlayerPrefsX.SetIntArray("HairArray", arrayOfHair);
                compruebaArrays();
                equiparPulsado();
            }
            else
            {
                error.Play();
            }
        }
        else if (monedasTotales >= arrayPreciosRopa[itemTemporal])
        {
            compra.Play();
            comprar.SetActive(value: false);
            equipar.SetActive(value: true);
            monedasTotales -= arrayPreciosRopa[itemTemporal];
            actualizaMonedas();
            Camiseta.GetComponent<Renderer>().material = ropaMaterials[itemTemporal];
            arrayOfRopa[itemTemporal] = 1;
            PlayerPrefsX.SetIntArray("RopaArray", arrayOfRopa);
            compruebaArrays();
            equiparPulsado();
        }
        else
        {
            error.Play();
        }
    }

    public void compruebaEquipado()
    {
        desactivaPelos();
        for (int i = 0; i < arrayOfSkins.Length; i++)
        {
            buttonsSkins[i].transform.GetChild(1).gameObject.SetActive(value: false);
        }
        for (int j = 0; j < arrayOfHair.Length; j++)
        {
            buttonsOfHair[j].transform.GetChild(1).gameObject.SetActive(value: false);
        }
        for (int k = 0; k < arrayOfRopa.Length; k++)
        {
            buttonsRopa[k].transform.GetChild(1).gameObject.SetActive(value: false);
        }
        skinActual = PlayerPrefs.GetInt("skinActual", 0);
        hairActual = PlayerPrefs.GetInt("hairActual", 0);
        ropaActual = PlayerPrefs.GetInt("ropaActual", 0);
        buttonsSkins[skinActual].transform.GetChild(1).gameObject.SetActive(value: true);
        buttonsOfHair[hairActual].transform.GetChild(1).gameObject.SetActive(value: true);
        buttonsRopa[ropaActual].transform.GetChild(1).gameObject.SetActive(value: true);
        Skin.GetComponent<Renderer>().material = skinMaterials[skinActual];
        Camiseta.GetComponent<Renderer>().material = ropaMaterials[ropaActual];
        switch (hairActual)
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

    public void equiparPulsado()
    {
        click.Play();
        if (modoTemporal == 0)
        {
            for (int i = 0; i < arrayOfSkins.Length; i++)
            {
                buttonsSkins[i].transform.GetChild(1).gameObject.SetActive(value: false);
            }
            buttonsSkins[itemTemporal].transform.GetChild(1).gameObject.SetActive(value: true);
            PlayerPrefs.SetInt("skinActual", itemTemporal);
        }
        else if (modoTemporal == 1)
        {
            for (int j = 0; j < arrayOfHair.Length; j++)
            {
                buttonsOfHair[j].transform.GetChild(1).gameObject.SetActive(value: false);
            }
            buttonsOfHair[itemTemporal].transform.GetChild(1).gameObject.SetActive(value: true);
            PlayerPrefs.SetInt("hairActual", itemTemporal);
        }
        else
        {
            for (int k = 0; k < arrayOfRopa.Length; k++)
            {
                buttonsRopa[k].transform.GetChild(1).gameObject.SetActive(value: false);
            }
            buttonsRopa[itemTemporal].transform.GetChild(1).gameObject.SetActive(value: true);
            PlayerPrefs.SetInt("ropaActual", itemTemporal);
        }
    }

    public void skinPulsado(int numSkin)
    {
        click.Play();
        comprar.SetActive(value: true);
        equipar.SetActive(value: false);
        Skin.GetComponent<Renderer>().material = skinMaterials[numSkin];
        itemTemporal = numSkin;
        if (arrayOfSkins[numSkin] == 1)
        {
            comprar.SetActive(value: false);
            equipar.SetActive(value: true);
        }
    }

    public void camisetaPulsado(int numCamiseta)
    {
        click.Play();
        comprar.SetActive(value: true);
        equipar.SetActive(value: false);
        Camiseta.GetComponent<Renderer>().material = ropaMaterials[numCamiseta];
        itemTemporal = numCamiseta;
        if (arrayOfRopa[numCamiseta] == 1)
        {
            comprar.SetActive(value: false);
            equipar.SetActive(value: true);
        }
    }

    public void peloPulsado(int numPeinado)
    {
        click.Play();
        comprar.SetActive(value: true);
        equipar.SetActive(value: false);
        desactivaPelos();
        switch (numPeinado)
        {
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
        itemTemporal = numPeinado;
        if (arrayOfHair[numPeinado] == 1)
        {
            comprar.SetActive(value: false);
            equipar.SetActive(value: true);
        }
    }

    public void volver()
    {
        click.Play();
        SceneManager.LoadScene("Splash");
    }
}
