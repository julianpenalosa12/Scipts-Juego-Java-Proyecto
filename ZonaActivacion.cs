using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZonaActivacion : MonoBehaviour
{
    public Vehiculos vehiculo; 
    
    private bool jugadorDentro = false;
    private bool yaActivado = false;
    
    public ControlNivel controlNivel;
    public static ZonaActivacion zonaActual;

    public GameObject botonCrear;
    public GameObject botonMover;
    void Start()
    {
       botonCrear.SetActive(false);
       botonMover.SetActive(false);

       if(vehiculo != null)
        {
            vehiculo.gameObject.SetActive(false);
        }  
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && !controlNivel.retoCompletado)
        {
        jugadorDentro = true;
        zonaActual = this;

       if(vehiculo.gameObject.activeSelf)
        {
            botonCrear.SetActive(false);
            botonMover.SetActive(true);
        }
        else
        {
            botonCrear.SetActive(true);
            botonMover.SetActive(false);
        }
        Debug.Log("Jugador entro a zona de vehiculo");
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
        jugadorDentro = false;

        if(botonCrear != null)
          botonCrear.SetActive(false);
        
        if(botonMover != null)
          botonMover.SetActive(false);
        

        if(zonaActual == this)zonaActual = null;
        }
    }

    public void CrearVehiculo()
    {
        if(!vehiculo.gameObject.activeSelf)
        {
            vehiculo.gameObject.SetActive(true);
        }

        botonCrear.SetActive(false);
        botonMover.SetActive(true);
    }

    
    public void MoverVehiculo()
    {
        if(vehiculo.gameObject.activeSelf)
        {
            vehiculo.Mover();
            controlNivel.RegistrarVehiculo();

            yaActivado = true;
            botonMover.SetActive(false);
            Debug.Log("mOVER PREsionado");
        }
    }
}
