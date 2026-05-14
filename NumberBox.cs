using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberBox : MonoBehaviour
{
   public int value;

   public bool canMove = true;

   Rigidbody2D rb;

   void Start()
   {
    rb = GetComponent<Rigidbody2D>();
   }

   void Update()
   {
     if(!canMove)
     {
        rb.velocity = Vector2.zero;
     }
   }
}
