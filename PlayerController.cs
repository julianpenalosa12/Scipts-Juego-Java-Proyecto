using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction MoveAction;
    Rigidbody2D rigidbody2d;
    Vector2 move;
    public float speed = 3.0f;
    Animator animator;
    Vector2 moveDirection = new Vector2(1,0);
    GameObject interactableObject;
    
    void Start()
    {   
     MoveAction.Enable();   
     rigidbody2d = GetComponent<Rigidbody2D>();
     animator = GetComponent<Animator>();
    }

    
    void Update()
    {
        move = MoveAction.ReadValue<Vector2>();
        
        if(!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y,0.0f))
        {
          moveDirection.Set(move.x,move.y);
          moveDirection.Normalize();
        }
        animator.SetFloat("Look X",moveDirection.x);
        animator.SetFloat("Look Y",moveDirection.y);
        animator.SetFloat("Speed",move.magnitude);

       if (Keyboard.current.eKey.wasPressedThisFrame)
{
    Debug.Log("E presionada");

    if (interactableObject != null)
    {
        Debug.Log("Objeto listo");
        interactableObject.GetComponent<Interactable>()?.Interact();
    }
    else
    {
        Debug.Log("No hay objeto interaccion");
    }

}
    
    }
    void FixedUpdate()
    {
        Vector2 position =(Vector2)rigidbody2d.position + move * speed * Time.deltaTime;
        rigidbody2d.MovePosition(position);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
          if(other.CompareTag("Interactable"))
          {
            interactableObject = other.gameObject;
            Debug.Log("Entre en zona de interaccion");
          }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        interactableObject = null;
        Debug.Log("Sali de zona de interaccion");
    }
    }
