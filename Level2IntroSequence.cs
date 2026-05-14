using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level2IntroSequence : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;
    public GameObject panel3;

    void Start()
    {
         StartCoroutine(ShowIntro());
    }

    IEnumerator ShowIntro()
    {
        
        panel1.SetActive(true);
        yield return new WaitForSecondsRealtime(4f);

        panel1.SetActive(false);
        panel2.SetActive(true);
        yield return new WaitForSecondsRealtime(4f);

        panel2.SetActive(false);
        panel3.SetActive(true);
        yield return new WaitForSecondsRealtime(4f);

        panel3.SetActive(false);

    }
}
