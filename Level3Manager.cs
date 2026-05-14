using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Level3Manager : MonoBehaviour
{
   public static Level3Manager Instance;

   int woodsCollected = 0;
   int woodsPlaced = 0;

   public GameObject[] bridgeParts;

   public GameObject bridgeBlocker;

   public TextMeshProUGUI woodText;

   public GameObject winPanel;

   public GameObject[] bridgeBlockers;

   public GameObject woodPanel;
   
   public bool challengeActivate = false;

   public GameObject woodParent;

   public TextMeshProUGUI scoreText;

   void Start()
   {
     woodParent.SetActive(false);
     scoreText.text = "Puntos: "+ GameManager.Instance.score;
   }


   void Awake()
   {
    Instance = this;
   } 

   public void AddWood()
   {
    if(!challengeActivate) return;
    woodsCollected++;
    Debug.Log("Madera: "+woodsCollected);
    UpdateUI();
   }

   public void PlaceWood()
   {

    if(!challengeActivate) return;

    if(woodsCollected > 0 && woodsPlaced < bridgeParts.Length)
    {
       woodsCollected--;
       UpdateUI();

       bridgeParts[woodsPlaced].SetActive(true);
       bridgeBlockers[woodsPlaced].SetActive(false);
       woodsPlaced++;

       Debug.Log("Colocando madera en el puente");

       if(woodsPlaced == bridgeParts.Length)
       {
          Debug.Log("Puente Completo");
          bridgeBlocker.SetActive(false);
          winPanel.SetActive(true);
          StartCoroutine(HidePanel(winPanel, 5f));
          woodPanel.SetActive(false);
          StartCoroutine(HidePanel(woodPanel, 5f));
          GameManager.Instance.AddPoints(10);
          Level3Manager.Instance.UpdateScoreUI();
       }
    }
   }

   void UpdateUI()
   {
     woodText.text = "Madera: " +woodsCollected + "/"+ bridgeParts.Length;
   }

   public void StartBridgeChallenge()
   {
     challengeActivate = true;
     woodPanel.SetActive(true);
     woodParent.SetActive(true);
   }

   IEnumerator HidePanel(GameObject panel, float time)
{
    yield return new WaitForSeconds(time);
    panel.SetActive(false);
}

 public void UpdateScoreUI()
 {
   scoreText.text = "Puntos: "+ GameManager.Instance.score;
 }
}
