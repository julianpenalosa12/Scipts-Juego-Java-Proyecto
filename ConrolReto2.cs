using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlReto2 : MonoBehaviour
{
    public int obstaculosResueltos = 0;
    public int objetivo = 3;

    public bool retoCompletado = false;

    public GameObject mensajeFinal;

    public GameObject panelHerramientas;
    public GameObject botonAbrirDiagrama;
    public GameObject botonUsar;

    public void RegistrarProgreso()
    {
        obstaculosResueltos++;

        Debug.Log("Progreso: " + obstaculosResueltos);

        if (obstaculosResueltos >= objetivo)
        {
            CompletarReto();
        }
    }

    void CompletarReto()
    {
        if (retoCompletado) return;
    retoCompletado = true;

    GameManager.Instance.AddPoints(10);

    mensajeFinal.SetActive(true);

    panelHerramientas.SetActive(false);
    botonAbrirDiagrama.SetActive(false);
    botonUsar.SetActive(false);

    StartCoroutine(OcultarMensaje());

    Debug.Log("Reto 2 completado");
    }

    IEnumerator OcultarMensaje()
    {
        yield return new WaitForSeconds(3f);

        mensajeFinal.SetActive(false);
    }
}
