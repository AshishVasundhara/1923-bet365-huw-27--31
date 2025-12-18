using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameScript : MonoBehaviour
{
    public GameObject panelPausa;

    public AudioSource click;

    //public Admobs admob;

    public void volver()
    {
        click.Play();
        //admob = GameObject.FindObjectOfType<Admobs>();
        //admob.ShowAds();
        SceneManager.LoadScene("Splash");
    }

    public void restart()
    {
        click.Play();
        //admob = GameObject.FindObjectOfType<Admobs>();
        //admob.ShowAds();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }

    public void PausaPulsado()
    {
        click.Play();
        if (panelPausa.activeSelf)
        {
            panelPausa.SetActive(value: false);
        }
        else
        {
            panelPausa.SetActive(value: true);
        }
    }


}
