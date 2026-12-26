using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class UiManager : MonoBehaviour
{
    public GameObject gamepanle;
    public GameObject clearpanel;
    public static UiManager Instance;
    public TextMeshProUGUI levelnumber;
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        levelnumber.text = "Level-" + PlayerPrefs.GetInt("level", 1).ToString();
        gamepanle.SetActive(true);
        clearpanel.SetActive(false);
        if (AdManager.instance)
        {
            AdManager.instance.showBannerAd();
            AdManager.instance.loadInterstitial();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void levelclear()
    {
        gamepanle.SetActive(false);
        clearpanel.SetActive(true);
    }

    public IEnumerator levelclear2()
    {
        if (Particaleffect.instance)
        {
            Particaleffect.instance.playpop();
        }
        yield return new WaitForSeconds(0.25f);
        levelclear();
        if (AdManager.instance)
        {
            AdManager.instance.showInterstitial();
        }
    }
    public void nextlevel()
    {
        if (PlayerPrefs.GetInt("level") >= (SceneManager.sceneCountInBuildSettings) - 1)
        {
            PlayerPrefs.SetInt("level", PlayerPrefs.GetInt("level", 1) + 1);
            int i = Random.Range(1, (SceneManager.sceneCountInBuildSettings));
            PlayerPrefs.SetInt("THISLEVEL", i);
            SceneManager.LoadScene(i);
        }
        else
        {
            PlayerPrefs.SetInt("level", SceneManager.GetActiveScene().buildIndex + 1);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void restartlevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
