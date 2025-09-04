using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int coinCount = 0;

    public TMP_Text coinText;

    private void Awake()
    {
        Reset();
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (coinCount>=10&&FindAnyObjectByType<PlayerScript>().gameObject.CompareTag("end"))
        {
            UIManager.Instance.ShowWinPanel();
        }
    }

    public void AddCoin(int value)
    {
        coinCount+=value;
        UpdateUI();
    }
    public void Reset()
    {
        Time.timeScale = 1f;
        coinCount =0;
        UpdateUI();
    }
    public void UpdateUI()
    {
        if (coinText) coinText.text =  coinCount.ToString();
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(FindUIWithDelay());
    }

    private System.Collections.IEnumerator FindUIWithDelay()
    {
        yield return null; 
        coinText = GameObject.FindWithTag("CoinText")?.GetComponent<TMP_Text>();
        UpdateUI();
    }

    

}


