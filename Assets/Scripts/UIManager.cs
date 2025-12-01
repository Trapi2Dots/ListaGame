using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;

    [SerializeField] Animator bookAnimator;
    [SerializeField] Animator backgroundFadeAnimator;
    [SerializeField] Animator handAnimator;

    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] GameObject restartGameButton;

    [SerializeField] private RectTransform textBubbleBackgroundTransform;
    [SerializeField] private TextMeshProUGUI textBubbleText;
    [SerializeField] private GameObject textBubble;
    [SerializeField] private Canvas canvas;
    // For references outside script
    public static UIManager Instance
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

    public GameObject[] endingList = new GameObject[9];
    private int endingID;

    private IEnumerator textBoxTimer;
    private bool isCoroutineRunning;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int i = 0; i < endingList.Length; i++)
        {
            endingList[i].SetActive(false);
        }
    }
    public void SetEndingID(int rawID)
    {
        endingID = rawID;
    }
    public void EnableEndingIcon()
    {
        endingList[endingID - 1].SetActive(true);
        Debug.Log(endingList[endingID - 1].name);
    }
    private void Update()
    {
        if (InputManager.Instance.GetOpenBook())
        {
            if (bookAnimator.GetBool("Close Book"))
            {
                OpenBook(false);
            }
            else
            {
                CloseBook(false);
            }
        }
    }
    public void UpdateTimer(int time)
    {
        timerText.text = time.ToString() + " s";
    }

    public void OpenBook(bool gameOver)
    {
        // Opens book 
        bookAnimator.SetBool("Open Book", true);
        bookAnimator.SetBool("Close Book", false);

        // Activates the button to restart game if book was opened at the end of the game
        if (gameOver)
        {
            restartGameButton.SetActive(true);
        }
    }
    public void CloseBook(bool restartGame)
    {
        // Closes book 
        bookAnimator.SetBool("Close Book", true);
        bookAnimator.SetBool("Open Book", false);

        // Deactivates the button to restart game if book was closed at the start of the game
        if (restartGame)
        {
            restartGameButton.SetActive(false);
        }
    }
    public void BackroundFadeIn()
    {
        // Fade in
        backgroundFadeAnimator.SetBool("Fade In", true);
        backgroundFadeAnimator.SetBool("Fade Out", false);
    }
    public void BackroundFadeOut()
    {
        // Fade in
        backgroundFadeAnimator.SetBool("Fade In", false);
        backgroundFadeAnimator.SetBool("Fade Out", true);
    }
    public void EnableTextBubble(InteractableInfo characterInfo, Transform characterTransform, bool gotKilled, bool specialInteraction)
    {
        textBubble.SetActive(true);
        // X position of the text bubble relative to the character clicked on
        float bubbleXPos = Camera.main.WorldToScreenPoint(characterTransform.position).x - textBubbleBackgroundTransform.rect.width / 2 * canvas.scaleFactor - 20 - (Camera.main.WorldToScreenPoint(characterTransform.position).x) * 0.02f;

        float bubbleYPos = Camera.main.WorldToScreenPoint(characterTransform.position).y + 30;
       
        if (gotKilled)
        {
            textBubble.GetComponent<RectTransform>().anchoredPosition = new Vector2(bubbleXPos, bubbleYPos - 10);
            textBubbleText.text = characterInfo.GetDeathText();
        }
        else if (specialInteraction)
        {
            // Applies only to LDMC, Alcoholic and child
            textBubble.GetComponent<RectTransform>().anchoredPosition = new Vector2(bubbleXPos, bubbleYPos);
            textBubbleText.text = characterInfo.GetSpecialText();
        }
        else
        {
            // If character isnt killed and isnt interacted with their special item
            textBubble.GetComponent<RectTransform>().anchoredPosition = new Vector2(bubbleXPos, bubbleYPos);
            textBubbleText.text = characterInfo.GetCharacterText();
        }
    }
    public void DisableTextBubble()
    {
        textBubble.SetActive(false);
        isCoroutineRunning = false;
    }
    public void StartTextCoroutine()
    {
        if (isCoroutineRunning)
        {
            StopCoroutine(textBoxTimer);
        }
        textBoxTimer = TextBoxCoroutine();
        StartCoroutine(textBoxTimer);
    }
    private IEnumerator TextBoxCoroutine()
    {
        isCoroutineRunning = true;
        yield return new WaitForSeconds(3);
        DisableTextBubble();
    }
    public void PlayWaveAnimation()
    {
        handAnimator.SetTrigger("Wave");
    }
}
