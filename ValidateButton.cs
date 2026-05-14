using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ValidateButton : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(CristalManager.Instance.challengeCompleted)return;
        
        if (other.CompareTag("Player"))
        {
            Debug.Log("Validando cristales");
            CristalManager.Instance.ValidateCristals();
        }
    }}
