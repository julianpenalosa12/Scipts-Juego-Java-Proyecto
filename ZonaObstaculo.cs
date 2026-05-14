using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZonaObstaculo : MonoBehaviour
{
    public static ZonaObstaculo zonaActual;

    public Obstaculo obstaculo;
    public GameObject botonUsar;

    public ControlReto2 controlReto2;

    public FeedbackUILv4RT2 feedback;

    void Start()
    {
        botonUsar.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && !obstaculo.resuelto && !controlReto2.retoCompletado)
        {
            if(controlReto2.retoCompletado) return;
           if(botonUsar != null)
           {
               botonUsar.SetActive(true);

           }
           
           zonaActual = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            if(controlReto2.retoCompletado) return;
            if(botonUsar != null)
            {
             botonUsar.SetActive(false);
            }
            zonaActual = null;
        }
    }

    public void UsarHerramienta()
    {

        if(controlReto2.retoCompletado)return;
        GameObject obj = GestorHerramientas.instancia.herrmientaActual;

        if(obj   == null) return;

        Herramientas h = obj.GetComponent<Herramientas>();
        
        bool correcto = h.Usar(obstaculo.tipo);

        if(correcto)
        {
          obstaculo.Resolver();
          controlReto2.RegistrarProgreso();
          feedback.MostrarCorrecto();
          Debug.Log(feedback);
          GestorHerramientas.instancia.EliminarHerramienta();
        }
        else
        {
            feedback.MostrarIncorrecto();
            GestorHerramientas.instancia.EliminarHerramienta();
        }
        
    }
}
