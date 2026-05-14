using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JugadorInteractableLv4Rt3 : MonoBehaviour
{
 public ObjetoInteractuableLv4Rt3 objetoActual;
 public ControlLv4Reto3 control;
 public GameObject botonUsar;


   void Start()
   {
    if(botonUsar != null)
       botonUsar.SetActive(false);
   }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(control != null && control.retoCompletado)
        {
            if(botonUsar != null)
               botonUsar.SetActive(false);

            return;   
        };
        var obj = other.GetComponent<ObjetoInteractuableLv4Rt3>();
        Debug.Log("Entró en trigger con: " + other.name);
        if(obj != null)
        {
            objetoActual = obj;

            if(botonUsar != null)
               botonUsar.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var obj = other.GetComponent<ObjetoInteractuableLv4Rt3>();

        if(obj != null && obj == objetoActual)
        {
            objetoActual = null;

            if(botonUsar != null)
                botonUsar.SetActive(false); 
        }
    }

void OnCollisionEnter2D(Collision2D other)
{
    
    var obj = other.gameObject.GetComponentInParent<ObjetoInteractuableLv4Rt3>();

    if(obj != null)
    {
        objetoActual = obj;
        Debug.Log("Objeto detectado: " + obj.name);
    }
}

void OnCollisionExit2D(Collision2D other)
{
    if(other.gameObject.GetComponentInParent<ObjetoInteractuableLv4Rt3>() != null)
    {
        objetoActual = null;
    }
}
    public void Interactuar()
    {
         if(control != null && control.retoCompletado)
        {
            if(botonUsar != null)
               botonUsar.SetActive(false);
            Debug.Log("reto completado");
            return;
        }

        if(objetoActual == null)
        {
            Debug.Log("NO hay objeto");
            return;
        }

        objetoActual.Interactuar();

        objetoActual = null;

        if(botonUsar != null)
            botonUsar.SetActive(false);
    
    }
}
