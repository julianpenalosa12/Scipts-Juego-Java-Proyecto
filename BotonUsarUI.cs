using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotonUsarUI : MonoBehaviour
{
 

     public void Usar()
    {
        if (ZonaObstaculo.zonaActual != null)
        {
            ZonaObstaculo.zonaActual.UsarHerramienta();
        }
    }
}
