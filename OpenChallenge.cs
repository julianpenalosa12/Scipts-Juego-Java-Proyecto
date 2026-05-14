using System.Collections;
using System.Collections.Generic;
using UnityEngine;

    public class OpenChallenge : Interactable
    {
      public int challengeID;
      public Level1Manager manager;

      public override void Interact()
      {
        Debug.Log("Interact ejecutado");
        manager.OpenChallenge(challengeID);
    }
    }

