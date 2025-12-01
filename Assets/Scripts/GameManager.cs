using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    // For references outside script
    public static GameManager Instance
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

    private UIManager uiManager;

    private GameObject personToSetActive;

    [SerializeField] private GameObject[] personArray;
    public List<GameObject> deactivePersonList = new List<GameObject>();

    public int deactivePersonCount;
    private IEnumerator personSpawnCoroutine;

    private int gameTimer;
    private IEnumerator timerCoroutine;
    public bool gameOver;

    [SerializeField] private Animator characterLeavingAnimator;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip thump;
    void Start()
    {
        for (int i = 0; i <= personArray.Length - 1; i++)
        {
            // Finds all people at game start and sets the deactivated person count to amount of people
            if (!personArray[i].activeSelf)
            {
                deactivePersonCount++;
            }
            else
            {
                // Failsafe if any people are active at game start
                personArray[i].SetActive(false);
                deactivePersonCount++;
            }
            // Adds all people to deactivated list
            deactivePersonList.Add(personArray[i]);
        }
        uiManager = UIManager.Instance;

        personSpawnCoroutine = PersonSpawner();
        timerCoroutine = TimerCoroutine();
        StartGame();
    }
    // START & END GAME FUNCTIONS
    public void StartGame()
    {
        InputManager.Instance.EnablePlayerControls();

        // Sets game lenght
        gameTimer = 30;
        UIManager.Instance.UpdateTimer(gameTimer);

        personSpawnCoroutine = PersonSpawner();
        timerCoroutine = TimerCoroutine();
        StartCoroutine(personSpawnCoroutine);
        StartCoroutine(timerCoroutine);

        // Resets menus to default state
        uiManager.CloseBook(true);
        uiManager.BackroundFadeOut();

        // Disables character leaving animation
        characterLeavingAnimator.SetBool("Leave", false);

        // Resets the rotations of all characters
        for (int i = 0; i <= personArray.Length - 1; i++)
        {
            if (!personArray[i].GetComponent<InteractableInfo>().GetIsAlive() || !personArray[i].GetComponent<InteractableMovement>().GetCanMove())
            {
                personArray[i].GetComponent<InteractableMovement>().ResetCharacter();
            }
        }
    }
    private void EndGame()
    {
        InputManager.Instance.DisablePlayerControls();
        InteractableLogic.Instance.CheckForLateEndings();

        StopAllCoroutines();

        uiManager.EnableEndingIcon();
        uiManager.OpenBook(true);
        uiManager.BackroundFadeIn();

        // Drops item if player is holding one
        if (ItemPickup.Instance.isHoldingItem)
        {
            ItemPickup.Instance.DropItem();
        }
        // Makes all characters left on screen leave
        characterLeavingAnimator.SetBool("Leave", true);
    }

    // COROUTINES
    // Spawns characters on a random interval
    private IEnumerator PersonSpawner()
    {
        while (gameTimer > 0)
        {
            if (deactivePersonCount > 0)
            {  
                // Finds a character with a random index to set active
                int randomCarListIndex = Random.Range(0, deactivePersonCount);

                // Defines and activates the character
                personToSetActive = deactivePersonList[randomCarListIndex];

                if (personToSetActive.GetComponent<InteractableMovement>() != null)
                {                   
                    personToSetActive.GetComponent<InteractableMovement>().SetPersonStartingPos();
                }
                personToSetActive.SetActive(true);
                            
                // Removes from list of deactivated characters
                deactivePersonList.Remove(personToSetActive);
                deactivePersonCount--;
            }
            // Waits between 0.5 and 1 second(s)
            yield return new WaitForSeconds(Random.Range(5, 11) * 0.1f);
        }
    }
    private IEnumerator TimerCoroutine()
    {
        uiManager.UpdateTimer(gameTimer);
        // Every second ticks down timer
        while (gameTimer > 0)
        {
            yield return new WaitForSeconds(1);
            gameTimer--;
            uiManager.UpdateTimer(gameTimer);
        }
        // Ends game when timer runs to zero
        EndGame();
    }
    public void PlayThump()
    {
        audioSource.PlayOneShot(thump);
    }
}
