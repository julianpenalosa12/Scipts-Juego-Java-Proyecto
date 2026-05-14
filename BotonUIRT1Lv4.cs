using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotonUIRT1Lv4 : MonoBehaviour
{

    public ControlNivel controlNivel;
    
    public void CrearCarro()
    {
        if(ZonaActivacion.zonaActual != null)
        {
            ZonaActivacion.zonaActual.CrearVehiculo();
        }
    }

    public void MoverCarro()
    {
        if(ZonaActivacion.zonaActual != null)
        {
            ZonaActivacion.zonaActual.MoverVehiculo();
        }
    }
}
