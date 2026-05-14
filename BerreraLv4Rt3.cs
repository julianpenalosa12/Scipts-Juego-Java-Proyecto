using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BerreraLv4Rt3 : ObjetoInteractuableLv4Rt3
{
     public GameObject[] barrerasDesaparecen;
    public GameObject[] barrerasAparecen;
    public ControlLv4Reto3 control;

    public override void Interactuar()
    {
        
        foreach(GameObject b in barrerasDesaparecen)
        {  
        if(b != null)
            b.SetActive(false);
        }

        // Encender las nuevas
        foreach(GameObject b in barrerasAparecen)
        {
          if(b != null)
            b.SetActive(true);
        }
       
    }
}
