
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
    public ParticleSystem landingDust;

    private Rigidbody2D rb;
    private BoxCollider2D box;
    private bool isGrounded = false;
    private bool isSliding = false;
    private bool touchStartedOnUI;
    private Coroutine slideCoroutine;
    private Vector2 startPosition;
    private Vector2 originalSize;
    private Animator animator;
    private bool wasGrounded;
    private bool ignoreInputUntilReleased = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();

        originalSize = box.size;
    }


    void Update()
    {
        if (Time.timeScale == 0f)
        {
            ignoreInputUntilReleased = true;
            touchStartedOnUI = false;
            return;
        }

        if (ignoreInputUntilReleased)
        {
            bool touchHeld = Touchscreen.current != null &&
                Touchscreen.current.primaryTouch.press.isPressed;

            bool mouseHeld = Mouse.current != null &&
                Mouse.current.leftButton.isPressed;

            bool jumpHeld = Keyboard.current != null &&
                Keyboard.current.spaceKey.isPressed;

            if (touchHeld || mouseHeld || jumpHeld)
                return;

            ignoreInputUntilReleased = false;
            return;
        }

        CheckGrounded();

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
                    CheckSwipe(Touchscreen.current.primaryTouch.position.ReadValue());

                touchStartedOnUI = false;
            }
        }

        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
                startPosition = Mouse.current.position.ReadValue();

            if (Mouse.current.leftButton.wasReleasedThisFrame)
                CheckSwipe(Mouse.current.position.ReadValue());
        }

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Jump();
        }

        if (transform.position.y < -6f)
        {
            GameManager gm = FindFirstObjectByType<GameManager>();

            if (gm != null)
                gm.GameOver();
        }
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

        foreach (RaycastResult result in results)
        {
            if (result.gameObject.GetComponentInParent<UnityEngine.UI.Button>() != null)
                return true;
        }

        return false;
    }

    void CheckSwipe(Vector2 endPosition)
    {
        if (!isGrounded)
            return;

        float difference = endPosition.y - startPosition.y;

        if (Mathf.Abs(difference) < 80 || difference > 0)
        {
            Jump();
        }
        else if (!isSliding)
        {
            slideCoroutine = StartCoroutine(Slide());
        }
    }

    void CheckGrounded()
    {
        wasGrounded = isGrounded;

        RaycastHit2D hit = Physics2D.Raycast(
            box.bounds.center,
            Vector2.down,
            box.bounds.extents.y + 0.05f,
            LayerMask.GetMask("Ground")
        );

        isGrounded = hit.collider != null;

        if (isGrounded && !wasGrounded)
        {
            AudioManager.Instance.PlayLand();
            animator.SetBool("IsJumping", false);

            if (landingDust != null)
            {
                landingDust.Play();
            }
        }
    }

    void Jump()
    {
        if (!isGrounded)
            return;

        // Cancel an active slide before jumping
        if (isSliding)
        {
            if (slideCoroutine != null)
            {
                StopCoroutine(slideCoroutine);
                slideCoroutine = null;
            }

            box.size = originalSize;
            isSliding = false;
            animator.SetBool("IsSliding", false);
        }

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        AudioManager.Instance.PlayJump();

        isGrounded = false;
        animator.SetBool("IsJumping", true);
    }

    IEnumerator Slide()
    {
        isSliding = true;

        AudioManager.Instance.PlaySlide();

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            -5f
        );
        animator.SetBool("IsSliding", true);

        box.size = new Vector2(originalSize.x, slideHeight);

        yield return new WaitForSecondsRealtime(slideDuration);

        box.size = originalSize;
        isSliding = false;
        animator.SetBool("IsSliding", false);

        slideCoroutine = null;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            CameraShake shake = Camera.main.GetComponent<CameraShake>();

            if (shake != null)
                shake.Shake();

            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null) gm.GameOver();
        }
    }

}
