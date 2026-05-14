using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelHerenciaUILv4Rt2 : MonoBehaviour
{
    public GameObject panelHerencia;

    public GameObject[] paneles;

    public GameObject botonabrir;

    public float tiempoPanel = 3f;

    public void IniciarTutorial()
    {
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        botonabrir.SetActive(false);

        for(int i = 0; i < paneles.Length; i++)
        {
            paneles[i].SetActive(true);
            yield return new WaitForSeconds(tiempoPanel);
            paneles[i].SetActive(false);
        }

        panelHerencia.SetActive(true);
    }

    public void abrir()
    {
       panelHerencia.SetActive(true);
    }

    public void Cerrar()
    {
         panelHerencia.SetActive(false);
         botonabrir.SetActive(true);
    }
}
