using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obstaculo : MonoBehaviour
{
   public string tipo;
   public bool resuelto = false;

   public void Resolver()
   {
     resuelto = true;
     gameObject.SetActive(false);
   }
}
