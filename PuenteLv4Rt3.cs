using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PuenteLv4Rt3 : ObjetoInteractuableLv4Rt3
{
public GameObject puenteVisual;

    private Collider2D col;
    bool yaUsado = false;
    public ControlLv4Reto3 control;
    public GameObject herramientaVisual;

    void Start()
    {
        col = GetComponent<Collider2D>();
    }

    public override void Interactuar()
    {
        if(yaUsado) return;

        yaUsado = true;

        puenteVisual.SetActive(true);

        if(col != null)
        {
            col.enabled = false;
        }

        Debug.Log("Puente activado correctamente");
        
        if(herramientaVisual != null)
          herramientaVisual.SetActive(true);  
    }
}
