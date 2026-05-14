using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeLoopZoneTrigger : MonoBehaviour
{
    public GameObject bridgeLoopPanel;
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;
    public GameObject panel4;

    bool tutorialShown = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            if(!tutorialShown)
            {
            tutorialShown = true;
            StartCoroutine(ShowPanelsAndStart());
            }
            else
        {
            BridgeLoopManager.Instance.OpenPanel();
        }
        }
        
    }

    IEnumerator ShowPanels()
    {
        Time.timeScale = 0f;

        yield return Show(panel1);
        yield return Show(panel2);
        yield return Show(panel3);
        yield return Show(panel4);

        Time.timeScale = 4f;
    }

    IEnumerator Show(GameObject panel)
    {
        if(panel != null)
        {
            panel.SetActive(true);
            yield return new WaitForSecondsRealtime(4f);
            panel.SetActive(false);
        }
    }

    IEnumerator ShowPanelsAndStart()
    {
        Time.timeScale = 0f;

        yield return Show(panel1);
        yield return Show(panel2);
        yield return Show(panel3);
        yield return Show(panel4);

        Time.timeScale = 4f;

        BridgeLoopManager.Instance.OpenPanel();
    }
}
