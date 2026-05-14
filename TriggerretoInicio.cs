using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerretoInicio : MonoBehaviour
{
  public ControlNivel controlNivel;
  
  public TutorialUILv4RT1 tutorialUI;

  void OnTriggerEnter2D(Collider2D other)
  {
     Debug.Log("Algo entró al trigger");

     if(other.CompareTag("Player"))
     {
       Debug.Log("Entró el jugador");
       tutorialUI.IniciarTutorial();
       controlNivel.IniciarReto();
       gameObject.SetActive(false);
     }
  }
}
