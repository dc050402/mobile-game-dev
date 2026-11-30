using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 10f;
    public float slideDuration = 0.8f;
    public float slideHeight = 0.5f;

    private Rigidbody2D rb;
    private BoxCollider2D box;
    private bool isGrounded = false;
    private bool isSliding = false;
    private bool touchStartedOnUI;

    private Vector2 startPosition;
    private Vector2 originalSize;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();

        originalSize = box.size;
    }

    void Update()
    {
        if (Touchscreen.current != null)
        {
            if (Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                startPosition = Touchscreen.current.primaryTouch.position.ReadValue();
                touchStartedOnUI = IsTouchOverUI(startPosition);
            }

            if (Touchscreen.current.primaryTouch.press.wasReleasedThisFrame)
            {
                if (!touchStartedOnUI)
                {
                    CheckSwipe(Touchscreen.current.primaryTouch.position.ReadValue());
                }

                touchStartedOnUI = false;
            }
        }

        // Mouse input for Unity Editor
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                startPosition = Mouse.current.position.ReadValue();

            if (Mouse.current.leftButton.wasReleasedThisFrame)
                CheckSwipe(Mouse.current.position.ReadValue());
        }

        // Keyboard jump
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded && !isSliding)
        {
            Jump();
        }

        if (transform.position.y < -6f)
            FindFirstObjectByType<GameManager>().GameOver();
    }

    bool IsTouchOverUI(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current);

        pointerData.position = position;

        List<RaycastResult> results = new List<RaycastResult>();

        EventSystem.current.RaycastAll(pointerData, results);

        return results.Count > 0;
    }

    void CheckSwipe(Vector2 endPosition)
    {
        float difference = endPosition.y - startPosition.y;

        if (!isGrounded || isSliding)
            return;

        if (Mathf.Abs(difference) < 80)
        {
            Jump();
        }
        else if (difference > 0)
        {
            Jump();
        }
        else
        {
            StartCoroutine(Slide());
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
    }

    IEnumerator Slide()
    {
        isSliding = true;
        box.size = new Vector2(originalSize.x, slideHeight);

        yield return new WaitForSeconds(slideDuration);

        box.size = originalSize;
        isSliding = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
            isGrounded = true;

        if (collision.gameObject.CompareTag("Obstacle"))
            FindFirstObjectByType<GameManager>().GameOver();
    }
}
