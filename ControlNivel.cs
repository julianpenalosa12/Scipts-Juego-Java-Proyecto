using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ControlNivel : MonoBehaviour
{
    public int vehiculosActivados = 0;
    public int objetivo = 3;
    
    public bool retoCompletado = false;
    
    public GameObject panelReto;
    public GameObject mensajeFinal;

  

    private GameObject vehiculoActual;

    public void IniciarReto()
    {
        panelReto.SetActive(true);
    }

    public void RegistrarVehiculo()
    {
        vehiculosActivados++;

        if(vehiculosActivados >= objetivo)
        {
           CompletarReto();
        }
    }

    void CompletarReto()
    {
    
    if (retoCompletado) return;
    retoCompletado = true;

    GameManager.Instance.AddPoints(10);

    panelReto.SetActive(false);
    mensajeFinal.SetActive(true);

    StartCoroutine(OcultarMensajeFinal());

    Debug.Log("Reto Completado");
    }

    IEnumerator OcultarMensajeFinal()
    {
        yield return new WaitForSeconds(3f);
        mensajeFinal.SetActive(false);
    }

}
