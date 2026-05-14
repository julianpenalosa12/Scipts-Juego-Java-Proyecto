using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitTriggerZone : MonoBehaviour
{
    public GameObject levelCompletePanel;
    

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
           if(ChestManager.Instance.completed){ 
          levelCompletePanel.SetActive(true);
    }
        }
        else
        {
            Debug.Log("Falta Completar el reto");


        }
    }
}
