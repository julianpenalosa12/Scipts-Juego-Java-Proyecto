using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialUILv4RT1 : MonoBehaviour
{
   public GameObject[] paneles;


   public ControlNivel controlNivel;

   public void IniciarTutorial()
   {
    StartCoroutine(SecuenciaTutorial());
   }
   
   IEnumerator SecuenciaTutorial()
   {
     for(int i =0; i < paneles.Length;i++)
     {
      paneles[i].SetActive(true);

      yield return new WaitForSeconds(4f);

      paneles[i].SetActive(false);
     }
     controlNivel.IniciarReto();
   }
}
