using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Level1Manager : MonoBehaviour
{
    public static Level1Manager Instance;
    
    [Header("UI")]
    public GameObject panel;
    public TMP_Text scoreText;
    public TMP_Text instructionText;
    public TMP_Dropdown typeDropdown;
    public TMP_InputField nameInput;
    public TMP_InputField valueInput;
    public TMP_Text feedbackText;

    [Header("Feedback Window")]
    public GameObject feedbackPanel;
    public TMP_Text feedbackMessage;

    [Header("Level Complete")]
    public GameObject LevelCompletePanel;

    
    int currentChallenge;

    public bool intDone;
    public bool stringDone;
    public bool doubleDone;
    public bool boolDone;

    void Awake()
    {
        Instance = this;
    }
    
      void Start()
      {
         panel.SetActive(false);
         scoreText.text = "Puntos: " + GameManager.Instance.score;
      }   
     
    public void OpenChallenge(int id)
    {
        currentChallenge = id;
        if(currentChallenge == 1 && intDone) return;
        if(currentChallenge == 2 && stringDone) return;
        if(currentChallenge == 3 && doubleDone) return;
        if(currentChallenge == 4 && boolDone) return;
        Debug.Log("OpenChallenge ejecutado con ID: " + id);
        panel.SetActive(true);
        Time.timeScale = 0f;

        switch(id){
            case 1:
              instructionText.text = "Crear variable: int edad = 18";
              break;
            
            case 2:
               instructionText.text = "Crear Variable: string nombre = Juan";  
               break;

            case 3:
               instructionText.text = "Crear variable : double pi = 3.14";
               break;
            case 4:
               instructionText.text = "Crear variable : boolean 1+1=2 = true";
               break;
        }
       
    }

    public void completeChallenge()
    {

        string selectedType = typeDropdown.options[typeDropdown.value].text;
        string name = nameInput.text.Trim();
        string value = valueInput.text.Trim();
         
        bool correct = false;

        switch(currentChallenge)
        {
            case 1:
            if(!intDone && selectedType == "int" && name == "edad" && value == "18")
            {
               intDone = true;
               correct = true;
            }
            break;
             
            case 2:
            if(!stringDone && selectedType == "string" && name == "nombre" && value == "Juan")
            {
              stringDone = true;
              correct = true;
            }
            break;

            case 3:
            if(!doubleDone && selectedType == "double" && name == "pi" && value == "3.14")
            {
              doubleDone = true;
              correct = true;
            }
            break;

            case 4:
            if(!boolDone && selectedType == "boolean" && name == "1+1=2" && value == "true")
            {
             boolDone = true;
             correct = true;
            }
            break;     
        }

        if(correct)
        {
             ShowFeedback(true);
             GameManager.Instance.AddPoints(10);
             scoreText.text = "Puntos :"+ GameManager.Instance.score;

             ClosePanel();
        }
        else
        {
            ShowFeedback(false);
        }

        CheckLevelComplete();
    }
  
    void CheckLevelComplete()
    {
         if(intDone && stringDone && doubleDone && boolDone)
         {
              ClosePanel();
              LevelCompletePanel.SetActive(true);
              Time.timeScale = 0f;
             //  Debug.Log("Nivel 1 Completado");
             
         }
    }
    
    public void ClosePanel()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;

        nameInput.text = "";
        valueInput.text = "";
        feedbackText.text = "";
    }

    void ShowFeedback(bool correct)
    {
       feedbackPanel.SetActive(true);

       if(correct)
       {
          feedbackMessage.text = "¡CORRECTO!";
          feedbackPanel.GetComponent<Image>().color = Color.green;
       }
       else
       {
          feedbackMessage.text = "¡INCORRECTO!";
          feedbackPanel.GetComponent<Image>().color = Color.red;
       }

       StartCoroutine(HideFeedback());
    }
     
     IEnumerator HideFeedback()
     {
        yield return new WaitForSecondsRealtime(2f);
        feedbackPanel.SetActive(false);
     }

    public void LoadNextLevel()
    {
      Time.timeScale = 1f;
      SceneManager.LoadScene("Level2");
    }
}
