using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotonSeleccionRT2Lv4 : MonoBehaviour
{
    public GameObject herramientaPrefab;

    public void Seleccionar()
    {
        GestorHerramientas.instancia.SeleccionarHerramienta(herramientaPrefab);
    }
}
