using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChestManager : MonoBehaviour
{
    public static ChestManager Instance;

    public int coins = 0;
    public int maxCoins = 5;
    

    public GameObject chestClosed;
    public GameObject chestOpen;

    public GameObject exit;

    public TextMeshProUGUI coinText;
    public GameObject coinPanel;

    public bool completed = false;
    bool started = false;

    public GameObject successPanel;
    public GameObject ExitPanel;

    void Awake()
    {
        Instance = this;
    }
    
    void Start()
    {
        UpdateUI();
    }

    public void StartChestChallenge()
    {
        started = true;
        coinPanel.SetActive(true);
    }

    public void AddCoin()
    {

        if(completed)return;

        if(!started || completed)return;

        coins++;

        Debug.Log("Monedas: " +coins);

        UpdateUI();

        if(coins >= maxCoins)
        {
            CompleteChallenge();
        }
    }

    void CompleteChallenge()
    {
        completed = true;

        Debug.Log("Cofe abierto");

        chestClosed.SetActive(false);
        chestOpen.SetActive(true);

        exit.SetActive(true);

        successPanel.SetActive(true);
        StartCoroutine(ShowNextPanel());

        coinPanel.SetActive(false);
        GameManager.Instance.AddPoints(10);
        Level3Manager.Instance.UpdateScoreUI();
    }

    void UpdateUI()
    {
        coinText.text = "Monedas: " + coins + "/" + maxCoins;
    }

    IEnumerator HidePanel(GameObject panel, float time)
    {
        yield return new WaitForSeconds(time);
        panel.SetActive(false);
    }

    IEnumerator ShowNextPanel()
    {
        yield return new WaitForSeconds(5f);
        successPanel.SetActive(false);
        ExitPanel.SetActive(true);
        yield return new WaitForSeconds(5f);
        ExitPanel.SetActive(false);
    }
}
