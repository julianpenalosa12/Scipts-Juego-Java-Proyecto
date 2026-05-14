using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GestorHerramientas : MonoBehaviour
{
    public static GestorHerramientas instancia;

    public GameObject herrmientaActual;

    void Awake()
    {
        instancia = this;
    }

    public void SeleccionarHerramienta(GameObject prefab)
    {
        if(herrmientaActual != null)
        {
           Destroy(herrmientaActual);
        }
        herrmientaActual = Instantiate(prefab);

        Debug.Log("Herramienta seleccionada: "+prefab.name);
    }

    public void EliminarHerramienta()
    {
        if(herrmientaActual != null)
        {
           Destroy(herrmientaActual);
           herrmientaActual = null;
        }
    }
}
