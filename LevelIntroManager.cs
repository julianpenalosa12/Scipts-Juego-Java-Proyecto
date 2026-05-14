using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelIntroManager : MonoBehaviour
{
   public GameObject panel1;
   public GameObject panel2;

   void Start()
   {
    StartCoroutine(ShowIntro());
   }

   IEnumerator ShowIntro()
   {
    panel1.SetActive(true);
    yield return new WaitForSeconds(3f);

    panel1.SetActive(false);

    panel2.SetActive(true);
    yield return new WaitForSeconds(3f);

    panel2.SetActive(false);
   }
}
