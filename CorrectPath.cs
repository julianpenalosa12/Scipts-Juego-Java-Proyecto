using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CorrectPath : MonoBehaviour
{
  bool activated = false;

  void OnTriggerEnter2D(Collider2D other)
  {
    if(activated)return;

    if(other.CompareTag("Player"))
    {
        activated = true;
        Level2Manager.Instance.Reto3Correcto();
    }
  }
}
