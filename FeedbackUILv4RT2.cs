using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeedbackUILv4RT2 : MonoBehaviour
{
    public GameObject panelCorrecto;
    public GameObject panelIncorrecto;

    public float tiempo = 2f;

    public void MostrarCorrecto()
    {
        StartCoroutine(Mostrar(panelCorrecto));
    }
    
    public void MostrarIncorrecto()
    {
        StartCoroutine(Mostrar(panelIncorrecto));
    }

    IEnumerator Mostrar(GameObject panel)
    {
       panel.SetActive(true);
       yield return new WaitForSeconds(tiempo);
       panel.SetActive(false);
    }
}
