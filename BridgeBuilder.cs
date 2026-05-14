using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BridgeBuilder : MonoBehaviour
{
    void OnTriggerStay2D(Collider2D other)
    {
         if(other.CompareTag("Player"))
         {
            
            if(Input.GetKeyDown(KeyCode.E))
            { 
            Level3Manager.Instance.PlaceWood();
            }
            
          
         }
    }
}
