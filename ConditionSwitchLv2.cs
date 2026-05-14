using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConditionSwitchLv2 : MonoBehaviour
{
   public int number;
   bool activated = false;

   SpriteRenderer sr;

   void Start()
   {
     sr = GetComponent<SpriteRenderer>();
   }

   void OnTriggerEnter2D(Collider2D other)
   {
     if(activated)return;

     if(Level2Manager.Instance.reto2Completed)return;

    if(other.CompareTag("Player"))
    {
      activated = true;

      if(number < Level2Manager.Instance.targetValue)
      {
        sr.color = Color.green;
      }
      else
      {
        sr.color = Color.red;
      }
      Level2Manager.Instance.CheckCondition(number);
    }
   }

   public void ResetSwitch()
   {
    activated = false;

    if(sr != null)
    {
      sr.color = Color.white;
    }
   }
}
