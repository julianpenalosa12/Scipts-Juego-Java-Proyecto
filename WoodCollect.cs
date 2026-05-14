using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WoodCollect : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(!Level3Manager.Instance.challengeActivate)return;

        if(other.CompareTag("Player"))
        {
             Level3Manager.Instance.AddWood();
             Destroy(gameObject);
        }
    }
}
