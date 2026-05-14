using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RockFallManager : MonoBehaviour
{
    public static RockFallManager Instance;

    public GameObject[] rocks;
    int rocksRemoved = 0;

    public GameObject successPanel; 

    bool completed = false;

    public TextMeshProUGUI rockText;

    public GameObject rockPanel;

    bool challengeStarted = false;

    public GameObject forStepsPanel;
    public TextMeshProUGUI forstepsText;

    int currentHits = 0;

    int maxHits = 8;

    void Start()
    {
        maxHits = rocks.Length;
        UpdateRockUI();
    }
    void Awake()
    {
        Instance = this;
    }

    public void HitLever()
    {

        if(!challengeStarted)return;

        if(completed)return;

        if(rocksRemoved < rocks.Length)
        { 
              rocks[rocksRemoved].SetActive(false);
              rocksRemoved++;

              currentHits++;

              UpdateRockUI();

              Debug.Log("Rocas removidas: "+ rocksRemoved);

              if(rocksRemoved == rocks.Length)
              {
                completeChallenge();
              }
        }

        UpdateForStepsUI();
    }
    void completeChallenge()
    {
        completed = true;

        Debug.Log("Camino desbloqueado");
        rockText.text += "Ciclo completado";

        successPanel.SetActive(true);
        StartCoroutine(HidePanel(successPanel, 5f));

        rockPanel.SetActive(false);
        forStepsPanel.SetActive(false);
        GameManager.Instance.AddPoints(10);
        Level3Manager.Instance.UpdateScoreUI();
    }

    IEnumerator HidePanel(GameObject panel, float time)
    {
        yield return new WaitForSeconds(time);
        panel.SetActive(false);
    }

    void UpdateRockUI()
    {
        rockText.text = 
        "   for(int i = 0;"+ currentHits+"< " + "8" + "; i++)\n"+
        "   {\n" +
        "       romperRoca();\n"+
        "   }\n";
    }

    public void StartRockChallenge()
    {
        challengeStarted = true;
        rockPanel.SetActive(true);
        forStepsPanel.SetActive(true);
        
        currentHits = 0;
        UpdateRockUI();
        UpdateForStepsUI();
    }

    void UpdateForStepsUI()
    {
        int i = currentHits;

        if(i<0)i=0;

        forstepsText.text =  "i= "+i;

    }
}
