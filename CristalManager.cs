using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CristalManager : MonoBehaviour
{
    public static CristalManager Instance;

    public Cristal[] Cristals;
    public GameObject rockBlock;
    public GameObject successPanel;
    public GameObject failPanel;
    
    public bool challengeCompleted = false;

    public bool challengeStarted = false;

    void Awake()
    {
        Instance = this;
    }

    public void ValidateCristals()
    {
        
        if(challengeCompleted) return;    

        int count = 0;

        for(int i =0; i< Cristals.Length; i++)
        {
            if(Cristals[i].isActivated)
            {
               count++;
            }
        }

        Debug.Log("Cristales Activados: "+count);

        if(count == 5)
        {
          Debug.Log("Correcto");

          challengeCompleted = true;

          rockBlock.SetActive(false);
          successPanel.SetActive(true);
          StartCoroutine(HidePanel(successPanel, 5f));
          GameManager.Instance.AddPoints(10);
          Level3Manager.Instance.UpdateScoreUI();
        }
        else
        {
            Debug.Log("Incorrecto");

            failPanel.SetActive(true);
            StartCoroutine(HidePanel(failPanel, 5f));

            ResetAllCristals();
        }
    }
    IEnumerator HidePanel(GameObject panel, float time)
{
    yield return new WaitForSeconds(time);
    panel.SetActive(false);
}

   void ResetAllCristals()
   {
    for(int i = 0;i< Cristals.Length; i++)
    {
         Cristals[i].ResetCristal();
    }
   }

   public void StartCristalChallenge()
   {
    challengeStarted = true;
   }
}
