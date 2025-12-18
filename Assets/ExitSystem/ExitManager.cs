using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitManager : MonoBehaviour
{
    public static ExitManager instance;

    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(instance.gameObject);
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

    }

    public GameObject ExitScreen;
    private int quick_count;

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            quick_count++;

            if (quick_count == 1)
            {
                StartCoroutine(ResetRoutine());
            }

            if (quick_count >= 2)
            {
                ExitScreen.SetActive(true);
            }
        }

    }
    public IEnumerator ResetRoutine()
    {
        yield return new WaitForSeconds(0.6f);

        if (quick_count == 1)
        {
            Reset();
        }
        quick_count = 0;
    }
    public void Reset()
    {
        Debug.Log("Escape GameScripts Reset");

        if (SceneManager.GetActiveScene().name != "Splash")
            SceneManager.LoadScene("Splash");
        //else
        //{
        //    Application.Quit();
        //}
    }

    public void ExitYesNoBtnClick(bool exit)
    {
        if (exit)
            Application.Quit();

        ExitScreen.SetActive(false);
    }



}

//// Update is called once per frame
//void Update()
//{
//    if (Input.GetKeyDown(KeyCode.Escape))
//    {
//        Time.timeScale = 0;
//        ExitPanel.SetActive(true);
//    }
//}


//public void ExitYesBtnClick()
//{
//    Application.Quit();
//}

//public void ExitNoBtnClick()
//{
//    Time.timeScale = 1;

//    ExitPanel.SetActive(false);
//}
