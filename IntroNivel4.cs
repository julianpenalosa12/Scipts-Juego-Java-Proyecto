using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroNivel4 : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;

    public float tiempoPanel = 4f;   
    public float tiempoFinal = 4f;  

    void Start()
    {
        StartCoroutine(SecuenciaIntro());
    }

    IEnumerator SecuenciaIntro()
    {
        panel1.SetActive(false);
        panel2.SetActive(false);

        panel1.SetActive(true);
        yield return new WaitForSeconds(tiempoPanel);

        panel1.SetActive(false);
        panel2.SetActive(true);
        yield return new WaitForSeconds(tiempoPanel);

        yield return new WaitForSeconds(tiempoFinal);
       
        panel2.SetActive(false);
    }
}
