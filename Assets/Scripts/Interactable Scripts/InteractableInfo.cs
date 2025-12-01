using UnityEngine;

public class InteractableInfo : MonoBehaviour
{


    /* ID MAP
     * ======================
     *        OBJECTS
     * ======================
     * 
     * 1 - Generic character 1
     * 1 - Generic character 2
     * 1 - Generic character 3
     * 2 - Wife
     * 3 - Child
     * 4 - Dad
     * 5 - John Business
     * 6 - Cornerstore alcoholic
     * 7 - Clone
     * 8 - Legally distinct mouse charachter
     * 9 - Hot dog salesman
     * 
     * 100 - Knife
     * 101 - ICEcube
     * 102 - Cat
     * 103 - Candy
     * 104 - Hot dog
     * 
     * 
     * ======================
     *        ENDINGS
     * ======================
     * 1 - Family Man
     * 2 - Ladies Man
     * 3 - Lonely
     * 4 - Day off
     * 5 - Free candy
     * 6 - Mario Mangione
     * 7 - Make Lista Great Again
     * 8 - Break the multiverse
     * 9 - Good Kitty
     */
    [SerializeField] private int objectID;
    [SerializeField] private bool isEnding;

    [SerializeField] private string text;
    [SerializeField] private string deathText;
    [SerializeField] private string specialText;

    public bool isAlive = true;

    private void Start()
    {
        if (objectID == 9 && !isEnding)
        {
            Animator animator = GetComponentInChildren<Animator>();
            // If the charcter is the salesman, makes it so it wont do the moving animation
            animator.SetBool("Is Alive", false);
            animator.SetBool("Is Salesman", true);
        }
    }

    public int GetObjectID()
    {
        return objectID;
    }
    public void SetAliveStatus(bool status)
    {
        isAlive = status;
    }
    public bool GetIsAlive()
    {
        return isAlive;
    }
    public string GetCharacterText()
    {
        return text;
    }
    public string GetDeathText()
    {
        return deathText;
    }
    public string GetSpecialText()
    {
        return specialText;
    }
}
