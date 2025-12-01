using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPickup : MonoBehaviour
{
    private static ItemPickup _instance;
    // For references outside script
    public static ItemPickup Instance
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

    private GameObject itemToHold;
    public bool isHoldingItem;


    void LateUpdate()
    {
        if (itemToHold != null)
        {
            itemToHold.transform.position = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()) + new Vector3(0, 0, 10);
        }
    }

    public void HoldItem(GameObject item)
    {
        if (isHoldingItem)
        {
            DropItem();
        }
        isHoldingItem = true;
        itemToHold = item;
        item.GetComponent<BoxCollider2D>().enabled = false;
    }
    public void DropItem()
    {
        // Makes it so item is clickable again
        itemToHold.GetComponent<BoxCollider2D>().enabled = true;

        // Resets all indincators of items being held and references to the item
        isHoldingItem = false;
        itemToHold = null;
        InteractableLogic.Instance.ResetHeldItemIndex();
    }
}
