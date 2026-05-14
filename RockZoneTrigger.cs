using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockZoneTrigger : MonoBehaviour
{
    bool activated = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(!activated && other.CompareTag("Player"))
        {
            activated = true;

            Debug.Log("Reto de rocas iniciado");

            RockFallManager.Instance.StartRockChallenge();
        }
    }
}
