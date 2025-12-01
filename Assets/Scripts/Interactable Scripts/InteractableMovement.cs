using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class InteractableMovement : MonoBehaviour
{
    private void Awake()
    {
        objectRb = GetComponent<Rigidbody2D>();
        gameManager = GameManager.Instance;
        interactableInfo = gameObject.GetComponent<InteractableInfo>();
    }

    private GameManager gameManager;
    private InteractableInfo interactableInfo;

    private Rigidbody2D objectRb;

    private Vector3 objectSpawnArea;
    private Vector3 objectDespawnArea;

    private IEnumerator movementStopCoroutine;
    public bool canMove = true;

    private void Start()
    {
        objectDespawnArea = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0));
        movementStopCoroutine = TemporaryMovementStop();
    }
    private void Update()
    {
        // If gameObject is offscreen, it disables the gameObject
        if (gameObject.transform.position.x > objectDespawnArea.x + 1)
        {
            gameObject.SetActive(false);
            gameManager.deactivePersonCount++;
            gameManager.deactivePersonList.Add(gameObject);
        }
    }

    private void FixedUpdate()
    {
        if (gameObject.activeSelf && interactableInfo.GetIsAlive() && canMove)
        {
            // Sets max velocity and moves object
            objectRb.linearVelocity = Vector2.ClampMagnitude(objectRb.linearVelocity, 2f);
            objectRb.AddForceX(Time.deltaTime * 10, ForceMode2D.Impulse);
        }
    }
    public void SetPersonStartingPos()
    {
        // X is slightly off screen on the left and y is between viewport positions 0 & 0.4
        objectSpawnArea = Camera.main.ViewportToWorldPoint(new Vector3(0, Random.Range(0, 5) * 0.01f + 0.33f, 0));
        gameObject.transform.position = new Vector2(objectSpawnArea.x - 1, objectSpawnArea.y);
    }
    public void NullVelocity(bool stop, bool mouse)
    {
        // Sets velocity to zero
        objectRb.linearVelocity = new Vector2(0, 0);

        // TEMPORARY STOPPING
        if (mouse || stop)
        {
            StartCoroutine(movementStopCoroutine);
            UIManager.Instance.StartTextCoroutine();
        }
        if (stop)
        {
            movementStopCoroutine = TemporaryMovementStop();
        }
    }
    public void KillCharacter(bool mouse)
    {
        // Rotates character to look like they are lyeing on the floor
        Transform transform = gameObject.transform;
        transform.position = new Vector3(transform.position.x + 0.5f, transform.position.y - 0.5f, 0);
        transform.Rotate(0, 0, 90);

        NullVelocity(false, mouse);

        // Gets the Is Alive bool in character visual and stops the bounce animation
        gameObject.GetComponentInChildren<Animator>().SetBool("Is Alive", false);
    }
    public void ResetCharacter()
    {
        // Resets the rotation of dead characters
        if (!interactableInfo.GetIsAlive())
        {
            gameObject.transform.Rotate(0, 0, -90);
            interactableInfo.SetAliveStatus(true);
        }
        SetCanMove(true);
    }
    private IEnumerator TemporaryMovementStop()
    {
        yield return new WaitForSeconds(3);
        SetCanMove(true);
    }
    public void SetCanMove(bool b)
    {
        canMove = b;
    }
    public bool GetCanMove()
    {
        return canMove;
    }
}
