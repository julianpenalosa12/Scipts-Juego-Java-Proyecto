using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject introPanel1;
    public GameObject introPanel2;
    public GameObject introPanel3;
    void Start()
    {
        StartCoroutine(ShowIntroSequence());    
    }
    
    IEnumerator ShowIntroSequence()
    {
        introPanel1.SetActive(true);
        yield return new WaitForSeconds(5f);
        introPanel1.SetActive(false);

        introPanel2.SetActive(true);
        yield return new WaitForSeconds(5f);
        introPanel2.SetActive(false);

        introPanel3.SetActive(true);
        yield return new WaitForSeconds(5f);
        introPanel3.SetActive(false);
    }

}
