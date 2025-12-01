using System;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class InteractableLogic : MonoBehaviour
{
    private static InteractableLogic _instance;
    // For references outside script
    public static InteractableLogic Instance
    {
        get
        {
            return _instance;
        }
    }
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            // If there is another instance, delete this
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    private int heldItemIndex = 0;

    public bool hasTalkedToWife;
    public bool hasTalkedToDad;
    public bool hasTalkedToChild;

    public int killCount;

    public int endingID;

    private bool isSpecialInteracion;
    // ===========================
    //     CHARACTER ACTIONS
    // ===========================

    public void DefaultPersonAction(GameObject character)
    {
        InteractableMovement interactableMovement;
        Animator animator = character.GetComponentInChildren<Animator>();
        InteractableInfo info = character.GetComponent<InteractableInfo>();

        // Plays interactio animation
        animator.SetTrigger("Interaction");
        UIManager.Instance.PlayWaveAnimation();
        GameManager.Instance.PlayThump();

        // Enables the character specific text

        if (character.GetComponent<InteractableMovement>() != null)
        {
            interactableMovement = character.GetComponent<InteractableMovement>();
            if (interactableMovement.GetCanMove())
            {
                // Pauses movement for text
                interactableMovement.SetCanMove(false);
                interactableMovement.NullVelocity(true, false);
            }
        }
        else
        {
            interactableMovement = null;
        }
        // Add sfx
        // Add text bubble maybe

        // Makes character drop dead when stabbed
        if (heldItemIndex == 100 /*Knife*/ && info.GetObjectID() != 10 && interactableMovement != null)
        {
            info.SetAliveStatus(false);
            interactableMovement.SetCanMove(false);
            interactableMovement.KillCharacter(false);
            UIManager.Instance.EnableTextBubble(info, character.transform, true, false);
        }
        else if (isSpecialInteracion)
        {
            UIManager.Instance.EnableTextBubble(info, character.transform, false, true);

            isSpecialInteracion = false;
        }
        else
        {
            UIManager.Instance.EnableTextBubble(info, character.transform, false, false);
        }
    }

    // Family actions
    public void WifeAction()
    {
        hasTalkedToWife = true;
        if (hasTalkedToChild && hasTalkedToDad && endingID == 0)
        {
            endingID = 1; /* Talk to family */
        }
    }
    public void ChildAction()
    {
        hasTalkedToChild = true;
        if (heldItemIndex == 103 && endingID == 0)
        {
            endingID = 4;
            isSpecialInteracion = true;
        }
        else if (hasTalkedToDad && hasTalkedToWife && endingID == 0)
        {
            endingID = 1; /* Talk to family */
        }
    }
    public void DadAction()
    {
        hasTalkedToDad = true;
        if (hasTalkedToChild && hasTalkedToWife && endingID == 0)
        {
            endingID = 1; /* Talk to family */
        }
    }

    // Other character actions
    public void JohnBusinessAction()
    {
        if (heldItemIndex == 100 /*Knife*/ && endingID == 0)
        {
            endingID = 5 /*Kill capitalist*/;
        }
    }
    public void CornerstoreAlcoholicAction()
    {
        if (heldItemIndex == 104/*Hot dog*/ && endingID == 0)
        {
            endingID = 3; /* Run off with alcoholic */
            isSpecialInteracion = true;
        }
    }
    public void CheckForLateEndings()
    {
        if (killCount >= 19 && endingID == 0)
        {
            // Kill Everybody
            endingID = 9;
        }
        else if (endingID == 0)
        {
            // Lonely
            endingID = 2;
        }
        // Gives ending ID to UIManager
        UIManager.Instance.SetEndingID(endingID);
        endingID = 0;
    }
    public void CloneAction()
    {
        if (endingID == 0)
        {
            endingID = 7; /* Click clone*/
        }
    }
    public void MouseAction(GameObject mouse)
    {
        InteractableMovement interactableMovement = mouse.GetComponent<InteractableMovement>();
        InteractableInfo info = mouse.GetComponent<InteractableInfo>();
        if (heldItemIndex == 102 /*Cat*/ && endingID == 0)
        {
            endingID = 8; /*Kill mickey mouse */

            isSpecialInteracion = true;
            info.SetAliveStatus(false);
            interactableMovement.SetCanMove(false);
            interactableMovement.KillCharacter(true);
        }
    }
    public void SalesmanAction(GameObject salesman)
    {
        if (heldItemIndex == 101 /* ICE */)
        {
            endingID = 6;
            salesman.SetActive(false);
        }
        else if (heldItemIndex == 100)
        {
            isSpecialInteracion = true;
        }
    }
    public void AddToKillCount()
    {
        killCount++;
    }

    // Item Actions
    public void KnifeAction()
    {
        heldItemIndex = 100;
    }
    public void ICEcubeAction()
    {
        heldItemIndex = 101;
    }
    public void CatAction()
    {
        heldItemIndex = 102;
    }
    public void CandyAction()
    {
        heldItemIndex = 103;
    }
    public void HotDogAction()
    {
        heldItemIndex = 104;
    }
    public void ResetHeldItemIndex()
    {
        heldItemIndex = 0;
    }
    public int GetHeldItemID()
    {
        return heldItemIndex;
    }
}