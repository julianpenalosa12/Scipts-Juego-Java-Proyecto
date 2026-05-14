using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerReto2 : MonoBehaviour
{
public GameObject panelHerramientas;

public ControlReto2 controlReto2;

public PanelHerenciaUILv4Rt2 tutorial;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !controlReto2.retoCompletado)
        {
            Debug.Log("Inició Reto 2");

            tutorial.IniciarTutorial();

            panelHerramientas.SetActive(true);

            gameObject.SetActive(false); 
        }
    }
}
