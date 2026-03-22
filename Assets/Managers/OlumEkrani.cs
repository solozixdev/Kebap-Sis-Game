using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OlumEkrani : MonoBehaviour
{
    public GameObject panel; // Panel referansı
    public TextMeshProUGUI skortext;
    public TextMeshProUGUI highskortext;
    public TextMeshProUGUI text;

    private int highscore;
    
    void Awake()
    {
        Destroyer.GameDone += GameDone;
        panel.SetActive(false); // Panel'i kapat

        if (PlayerPrefs.HasKey("rekor"))
        {
            highscore = PlayerPrefs.GetInt("rekor");
        }
        else
        {
            PlayerPrefs.SetInt("rekor",0);
            highscore = 0;
        }
    }

    void GameDone()
    {
        panel.SetActive(true); // Panel'i aç

        highskortext.text = $"Highscore : {highscore}";
        skortext.text = $"Score : {SkorManager.Instance.skor}";
        if(SkorManager.Instance.skor > highscore)
        {
            PlayerPrefs.SetInt("rekor", SkorManager.Instance.skor);
            highscore = SkorManager.Instance.skor;
            text.text = "New Record!";
        }
        else
        {
            text.text = " ";
        }
    }

    public void YenidenBaslat()
    {
        Time.timeScale = 1f; // Pause varsa sıfırla
        SceneManager.LoadScene("Play");
        gameObject.SetActive(false);
    }
    
    void OnDestroy()
    {
        Destroyer.GameDone -= GameDone; // Event temizle
    }
}