using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private InputManager inputManager;
    [SerializeField] private ItemPickup itemPickup;
    private GameObject hitObject;
    void Start()
    {
        inputManager = InputManager.Instance;
    }

    void Update()
    {
        if (inputManager.GetPlayerClick())
        {
            // Gets raycast start and target
            Vector3 cameraPos = Camera.main.transform.position;
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            RaycastHit2D raycastHit2D = Physics2D.Raycast(mousePos, cameraPos);

            if (Physics2D.Raycast(mousePos, cameraPos))
            {
                hitObject = raycastHit2D.collider.gameObject;

                if (hitObject.CompareTag("Person"))
                {
                    // If hits person does actions based on character type
                    PersonActions();
                }

                if (hitObject.CompareTag("Item"))
                {
                    // If hits item, picks up item
                    ItemActions();
                }
            }
            else
            {
                // Resets hitObject if nothing is clicked on
                hitObject = null;
            }
            // If nothing is clicked on, drop item
            if (itemPickup.isHoldingItem && hitObject == null)
            {
                itemPickup.DropItem();
            }
        }
    }
    private void PersonActions()
    {
        // If the clicked on collider has an InteracatbleMovement object, then proceed
        if (hitObject.GetComponent<InteractableInfo>() != null)
        {
            // Sets InteractableInfo Instance to clicked on objects
            InteractableInfo interactableInfo = hitObject.GetComponent<InteractableInfo>();
            int interactableID = interactableInfo.GetObjectID();

            if (interactableInfo.isAlive)
            {
                switch (interactableID)
                {
                    case 1:
                        Debug.Log("Default Person");
                        break;

                    case 2:
                        Debug.Log("Wife");
                        InteractableLogic.Instance.WifeAction();
                        break;

                    case 3:
                        Debug.Log("Child");
                        InteractableLogic.Instance.ChildAction();
                        break;

                    case 4:
                        Debug.Log("Dad");
                        InteractableLogic.Instance.DadAction();
                        break;

                    case 5:
                        Debug.Log("John Business");
                        InteractableLogic.Instance.JohnBusinessAction();
                        break;
                    case 6:
                        Debug.Log("Alcoholic");
                        InteractableLogic.Instance.CornerstoreAlcoholicAction();
                        break;
                    case 7:
                        Debug.Log("Clone");
                        InteractableLogic.Instance.CloneAction();
                        break;
                    case 8:
                        Debug.Log("Legally distinct mouse character");
                        InteractableLogic.Instance.MouseAction(hitObject);
                        break;
                    case 9:
                        Debug.Log("Hot dog salesman");
                        InteractableLogic.Instance.SalesmanAction(hitObject);
                        break;
                }
                // Triggers no matter what person was clicked
                InteractableLogic.Instance.DefaultPersonAction(hitObject);
                if (InteractableLogic.Instance.GetHeldItemID() == 100)
                {
                    InteractableLogic.Instance.AddToKillCount();
                }
            }
        }
    }

    private void ItemActions()
    {
        // If the clicked on collider has an InteracatbleMovement object, then proceed
        if (hitObject.GetComponent<InteractableInfo>() != null)
        {
            // Sets InteractableInfo Instance to clicked on objects
            InteractableInfo interactableInfo = hitObject.GetComponent<InteractableInfo>();
            int interactableID = interactableInfo.GetObjectID();

            switch (interactableID)
            {
                case 100:
                    Debug.Log("Knife");
                    InteractableLogic.Instance.KnifeAction();
                    itemPickup.HoldItem(hitObject);
                    break;

                case 101:
                    Debug.Log("ICEcube");
                    InteractableLogic.Instance.ICEcubeAction();
                    itemPickup.HoldItem(hitObject);
                    break;

                case 102:
                    Debug.Log("Cat");
                    InteractableLogic.Instance.CatAction();
                    itemPickup.HoldItem(hitObject);
                    break;

                case 103:
                    Debug.Log("Candy");
                    InteractableLogic.Instance.CandyAction();
                    itemPickup.HoldItem(hitObject);
                    break;

                case 104:
                    Debug.Log("Hot dog");
                    InteractableLogic.Instance.HotDogAction();
                    itemPickup.HoldItem(hitObject);
                    break;
            }
        }
    }
}