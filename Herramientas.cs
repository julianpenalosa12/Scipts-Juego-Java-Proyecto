using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Herramientas : MonoBehaviour
{
    public string tipo;

    public virtual bool Usar(string tipoObstaculo)
    {
        if(tipoObstaculo == tipo)
        {
             Debug.Log("Correcto");
             return true;
        }
        Debug.Log("Incorrecto");
        return false;
    }
}
