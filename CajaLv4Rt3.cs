using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CajaLv4Rt3 : ObjetoInteractuableLv4Rt3
{
    public float distancia = 2f;
    public float velocidad = 2f;

    private bool moviendo = false;
    private Vector3 destino;
    bool yaUsado = false;
    public ControlLv4Reto3 control;

    public GameObject herramientaVisual;

    public override void Interactuar()
    {
        if(yaUsado) return;
       
        yaUsado = true;
        
        if(!moviendo)
        {
           destino = transform.position + Vector3.right * distancia;
           StartCoroutine(Mover());
        }
        


  if(herramientaVisual != null)
    {
        herramientaVisual.SetActive(true);
    }
    }

    System.Collections.IEnumerator Mover()
    {
        moviendo = true;

        while(Vector3.Distance(transform.position, destino) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                destino,
                velocidad * Time.deltaTime
            );

            yield return null;
        }

        moviendo = false;
    }
    
    public enum TipoHerramienta
    {
     Horca,
     Martillo 
    }

    public TipoHerramienta tipoHerramienta;
}
