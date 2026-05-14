using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerReto3Lv4 : MonoBehaviour
{
    public GameObject[] paneles; // los 4 paneles
    public float tiempo = 2.5f;
    public GameObject botonUsar;

    private bool yaActivado = false;

     void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && !yaActivado)
        {
            yaActivado = true;

            
            GetComponent<Collider2D>().enabled = false;

            StartCoroutine(MostrarPaneles());
        }
    }

    IEnumerator MostrarPaneles()
    {
        // Apaga todos por seguridad
        foreach(GameObject p in paneles)
        {
            p.SetActive(false);
        }

        for(int i = 0; i < paneles.Length; i++)
        {
            paneles[i].SetActive(true);

            yield return new WaitForSeconds(tiempo);

            paneles[i].SetActive(false);
        }

        botonUsar.SetActive(true);
    }
}
