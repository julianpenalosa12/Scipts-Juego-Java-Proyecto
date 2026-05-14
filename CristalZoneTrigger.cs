using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CristalZoneTrigger : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;
    public GameObject panel4;
    
    bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
      if(!activated && other.CompareTag("Player"))
      {
        activated = true;

        Debug.Log("Reto 2 iniciado");

        CristalManager.Instance.StartCristalChallenge();

        StartCoroutine(ShowPanels());
      }
    }

    IEnumerator ShowPanels()
    {
        if(panel1 != null)
        {
           panel1.SetActive(true);
           yield return new WaitForSeconds(5f);
           panel1.SetActive(false);
        }
        if(panel2 != null)
        {
           panel2.SetActive(true);
           yield return new WaitForSeconds(5f);
           panel2.SetActive(false);
        }
        if(panel3 != null)
        {
           panel3.SetActive(true);
           yield return new WaitForSeconds(5f);
           panel3.SetActive(false);
        }
        if(panel4 != null)
        {
           panel4.SetActive(true);
           yield return new WaitForSeconds(5f);
           panel4.SetActive(false);
        }
    }
}
