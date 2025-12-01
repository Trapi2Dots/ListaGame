using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private static InputManager _instance;
    // For references outside script
    public static InputManager Instance
    {
        get
        {
            return _instance;
        }
    }

    private PlayerControls playerControls;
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
        playerControls = new PlayerControls();
    }

    // Called upon starting and ending the game
    public void EnablePlayerControls()
    {
        playerControls.Enable();
    }
    public void DisablePlayerControls()
    {
        playerControls.Disable();
    }

    public bool GetPlayerClick()
    {
        return playerControls.Gameplay.Click.triggered;
    }
    public bool GetOpenBook()
    {
        return playerControls.Gameplay.OpenBook.triggered;
    }
}