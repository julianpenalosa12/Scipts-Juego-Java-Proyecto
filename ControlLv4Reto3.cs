using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ControlLv4Reto3 : MonoBehaviour
{
     public int acciones = 0;
    public int objetivo = 3;

    public bool retoCompletado = false;
    
    public GameObject panelRetoCompletado;
    public GameObject panelNivelCompletado;
    public GameObject botonUsar;
    public GameObject[] iconosUI;
    public GameObject panelCodigo;
    public TMP_Text textoCodigo;

    public void RegistrarAccion()
    {
        if(retoCompletado)return;
        acciones++;

        if(acciones >= objetivo)
        {
            StartCoroutine(Finalizar());
        }
    }

    IEnumerator Finalizar()
    {

        if(retoCompletado) yield break;
        retoCompletado = true;

        while(panelCodigo != null && panelCodigo.activeSelf)
        {
          yield return null;
        }

        GameManager.Instance.AddPoints(10);

        panelRetoCompletado.SetActive(true);
        
        foreach(GameObject icono in iconosUI)
        {
          if(icono != null)
            icono.SetActive(false);
        }

        if(botonUsar != null)
             botonUsar.SetActive(false);

        yield return new WaitForSeconds(3f);

        panelRetoCompletado.SetActive(false);
        panelNivelCompletado.SetActive(true);

        yield return new WaitForSeconds(3f);

        panelNivelCompletado.SetActive(false);
    }

    public HerramientaLv4Rt3[] cajaHerramientas = new HerramientaLv4Rt3[3];
    int indice = 0;

    public void AgregarHerramienta(HerramientaLv4Rt3 h)
{
    if(indice < cajaHerramientas.Length)
    {
        cajaHerramientas[indice] = h;

        
        if(iconosUI[indice] != null)
            iconosUI[indice].SetActive(true);

        
        if(textoCodigo != null && panelCodigo != null)
        {
            textoCodigo.text = ">> " + h.GetType().Name + ".Usar();";
            panelCodigo.SetActive(true);
            StartCoroutine(OcultarCodigo());
        }

        indice++;
    }
}

    public void UsarHerramientas()
    {
        for(int i =0;i < cajaHerramientas.Length;i++)
        {
            if(cajaHerramientas[i] != null)
            {
              cajaHerramientas[i].Usar();
            }
        }

        Debug.Log("Toda las herramientas usadas");

        //StartCoroutine(Finalizar());
    }

    IEnumerator OcultarCodigo()
{
    yield return new WaitForSeconds(2f);
    panelCodigo.SetActive(false);
}
}
