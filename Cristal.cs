using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cristal : MonoBehaviour
{
    public bool isActivated = false;
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Activate();
        }
    }

    public void Activate()
    {
        if (isActivated) return;

        if(CristalManager.Instance != null && CristalManager.Instance.challengeCompleted)return;
        isActivated = true;
        Debug.Log("Cristal activado");

        if (sr != null)
        {
            sr.color = Color.green;
        }
    }

    public void ResetCristal()
    {
        isActivated = false;

        if(sr != null)
        {
        sr.color = Color.white;
        }
    }
}
