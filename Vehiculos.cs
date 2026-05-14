using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vehiculos : MonoBehaviour
{
    public float velocidad = 3f;
    private bool activo = false;

    void Update()
    {
        if(activo)
        {  
        transform.Translate(Vector2.right * velocidad * Time.deltaTime);
        }
    }

    public void Mover()
    {
        activo = true;
    }

    void OnEnable()
    {
        activo = false;
    }
}
