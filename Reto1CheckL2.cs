using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reto1CheckL2 : MonoBehaviour
{

    public enum conditionType
    {
        Greater,
        Less,
        Equal
    }

    public conditionType condition;
    public int targetValue;
    bool completed = false;
    
    void OnTriggerEnter2D(Collider2D other)
    {
       if(completed)return;

       NumberBox box = other.GetComponent<NumberBox>();

       if(box != null)
       {
           bool correct = false;

           switch(condition)
           {
            case conditionType.Greater:
            correct = box.value > targetValue;
            break;

            case conditionType.Less:
            correct = box.value < targetValue;
            break;

            case conditionType.Equal:
            correct = box.value == targetValue;
            break;
           }

           if(correct)
           {
             completed = true;
             
             Rigidbody2D rb = box.GetComponent<Rigidbody2D>();
             rb.constraints = RigidbodyConstraints2D.FreezeAll;

             Level2Manager.Instance.CorrectAltar();
           }
           else
           {
             Level2Manager.Instance.IncorrectAltar();
           }
       }
    }
}
