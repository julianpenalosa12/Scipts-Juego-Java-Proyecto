using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BridgeLoopManager : MonoBehaviour
{

  public GameObject[] bridgeParts;
  public static BridgeLoopManager Instance;
  public TMP_InputField inputField;
  public TextMeshProUGUI resultText;
  public TextMeshProUGUI CodeText;
  public GameObject bridgeLoopPanel;
  public GameObject bridgeBlocker;
  bool completed = false;

  int required = 4;

  void Awake()
  {
    Instance = this;
  }

  public void RunLoop()
  {
    int n;
    if(completed)return;

    if(!int.TryParse(inputField.text, out n))
    {
       resultText.text = "Ingresa un número Válido";
       return;
    }

    ResetBridge();

    for(int i =0; i <= n;i++)
    {
          if(i < bridgeParts.Length)
          {
            bridgeParts[i].SetActive(true);
          }
    }

    UpdateCodeUI(n);

    if(n == required - 1)
    {
        resultText.text = "Correcto: el ciclo se ejecutó exactamente 4 veces";
        bridgeBlocker.SetActive(false);
        completed = true;
        GameManager.Instance.AddPoints(10);
        Level3Manager.Instance.UpdateScoreUI();
        StartCoroutine(CloseAfterDelay());
    }
    else if(n < required)
    {
        resultText.text = "El ciclo se ejecutó menos veces de las necesarias";
    }
    else
    {
         resultText.text = "El ciclo se ejecutó más veces de lo necesario";
    }

    
  }

void ResetBridge()
{
    for(int i = 0;i < bridgeParts.Length;i++)
    {
        bridgeParts[i].SetActive(false);
    }
}
 
void UpdateCodeUI(int n)
{
   CodeText.text =
   "for(int i = 0; i <="+ n + "; i++)\n"+
   "{\n"+
   "   construirSeccionDePuente();\n"+
   "}"; 
}

public void ClosePanel()
{
   bridgeLoopPanel.SetActive(false);    

   Time.timeScale= 1f;
}

public void OpenPanel()
{
    if(completed)return;

    bridgeLoopPanel.SetActive(true);

    Time.timeScale = 0f;

}

 IEnumerator CloseAfterDelay()
 {
    yield return new WaitForSecondsRealtime(2f);

    bridgeLoopPanel.SetActive(false);
    Time.timeScale = 1f;
 }

}
