   using System.Collections;
   using System.Collections.Generic;
   using UnityEngine;
   using TMPro;
   using UnityEngine.SceneManagement;

   public class Level2Manager : MonoBehaviour
   {
   public static Level2Manager Instance;

   public GameObject feedbackPanel;
   public TMP_Text feedbackText;

   public GameObject rockBlock;
   public int targetValue = 6;

   int correctSwitches = 0;
   int requiredCorrect = 2;

   int altarsCompleted = 0;

   public bool reto2Completed = false;

   public GameObject rockBlockReto3;
  
   bool reto3Completed = false;

   public TMP_Text scoreText;

   public GameObject levelCompletePanel;

   void Awake()
   {
      Instance = this;
   }

   void Start()
   {
      feedbackPanel.SetActive(false);
      scoreText.text = "Puntos: "+ GameManager.Instance.score;
   }

   public void CorrectAltar()
   {
      altarsCompleted++;

      ShowMessage("¡Altar correcto!");

      if(altarsCompleted == 3)
      {
         Invoke(nameof(RetoCompleto), 1.5f); 
      }
   }

   public void IncorrectAltar()
   {
      ShowMessage("Caja incorrecta para este altar");
   }

   void RetoCompleto()
   {
      ShowMessage("¡Reto 1 Completado!");

      GameManager.Instance.AddPoints(10);
      scoreText.text = "Puntos: " + GameManager.Instance.score;

      NumberBox[] boxes = FindObjectsOfType<NumberBox>();

      foreach(NumberBox box in boxes)
      {
         box.canMove = false;
      }

      CheckNivelCompleto();
   }

   public void ShowMessage(string msg)
   {
      
      feedbackPanel.SetActive(true);
      feedbackText.text = msg;

      Invoke(nameof(HideMessage),2f);
      Debug.Log("Panel Activo");
   }

   void HideMessage()
   {
      feedbackPanel.SetActive(false);
   }

   public void CheckCondition(int number)
   {
      
      if(reto2Completed)return;

      if(number < targetValue)
      {
            correctSwitches++;
            ShowMessage("Condición verdadera");
           
            if(correctSwitches >= requiredCorrect)
            {
              RemoveRock();  
              Reto2Completo();
            }
      }
      
      else
      {
         ShowMessage("Condición falsa");

         StartCoroutine(ResetAfterDelay());
      }
   }

   void RemoveRock()
   {
      rockBlock.SetActive(false);
   }

   void Reto2Completo()
   {
      reto2Completed = true;
      ShowMessage("¡Reto 2 Completado!");
      GameManager.Instance.AddPoints(10);
      scoreText.text = "Puntos: " + GameManager.Instance.score;

      CheckNivelCompleto();
   }

   public void Reto3Correcto()
   {
      if(reto3Completed)return;

      reto3Completed = true;

      ShowMessage("¡Condición verdadera!");

      rockBlockReto3.SetActive(false);

      GameManager.Instance.AddPoints(10);
      scoreText.text = "Puntos: " + GameManager.Instance.score;

      Invoke(nameof(Reto3Completo),1.5f);
   }

   void Reto3Completo()
   {
      ShowMessage("¡Reto 3 Completado!");

      CheckNivelCompleto();
   }

   void Nivel2Completo()
   {
      ShowMessage("¡NIVEL 2 COMPLETADO!");      

      levelCompletePanel.SetActive(true);

      Time.timeScale = 0f;
   }

   public void LoadLevel()
   {
      Time.timeScale = 1f;
      SceneManager.LoadScene("Level3");
   }

   void CheckNivelCompleto()
   {
      if(altarsCompleted == 3 && reto2Completed && reto3Completed)
      { 
         Nivel2Completo();
      }
   }
      void ResetReto2()
      {
        correctSwitches = 0;
        
        ConditionSwitchLv2[] switches = FindObjectsOfType<ConditionSwitchLv2>();

        foreach(ConditionSwitchLv2 sw in switches)
        {
           sw.ResetSwitch();
        }

        Debug.Log("Reto 2 Reiniciado");
      }
     
     IEnumerator ResetAfterDelay()
     {
       yield return new WaitForSeconds(1f);
       ResetReto2();
     }
   }
