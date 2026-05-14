using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smootSpeed = 5f;
    public Vector3 offset;

    public float minX;
    public float maxX;
    public float minY;
    public float maxY;


    void LateUpdate()
    {
        if(target == null)return;

        Vector3 desiredPosition = target.position + offset;

        desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
        desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        desiredPosition.z = -10f;

        transform.position = Vector3.Lerp(transform.position,desiredPosition, smootSpeed*Time.deltaTime);
    }
}
