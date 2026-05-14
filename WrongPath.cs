using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WrongPath : MonoBehaviour
{
    public Transform respwanPoint;

    void OnTriggerEnter2D(Collider2D other)
    {
      if(other.CompareTag("Player"))
      {
         other.transform.position = respwanPoint.position;
         Level2Manager.Instance.ShowMessage("Condición falsa,"+"\n"+"intenta otro camino");
      }
    }
}
