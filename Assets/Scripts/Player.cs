using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed;
    public float jumpAmount;
    float inputMovement;

    [SerializeField] private Animator _animator;
    [SerializeField] SpriteRenderer _spriteRenderer;
    private float xPosLastFrame;
    Rigidbody2D rb;

    bool touchesGround;
    public Transform groundChecker;
    public LayerMask groundMask;

    public float radius; // the radius of the ground check

    public GameObject soundObject;

    [SerializeField] private GameObject lightDeafult, lightChamber;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        lightDeafult.SetActive(true);
        lightChamber.SetActive(false);

    }

    private void FixedUpdate()
    {
        touchesGround = Physics2D.OverlapCircle(groundChecker.position, radius, groundMask);  // Check if player is on the ground
        inputMovement = Input.GetAxis("Horizontal");

        // Apply horizontal movement while preserving vertical velocity
        rb.linearVelocity = new Vector2(inputMovement * speed, rb.linearVelocity.y);

        // Update animation based on horizontal movement
        if (inputMovement != 0)
        {
            _animator.SetBool("isRunning", true);
        }
        else
        {
            _animator.SetBool("isRunning", false);
        }
    }

    void Update()
    {
        // Jump logic: only jump when on the ground  Input.GetKeyDown(KeyCode.J)
        if ( Input.GetKeyDown(KeyCode.Space))
        {
            soundObject.GetComponent<AudioSource>().Play();

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0); // Reset any existing vertical velocity
            rb.AddForce(Vector2.up * jumpAmount, ForceMode2D.Impulse);  // Apply jump force
        }

        // Flip character direction based on movement
        FlipCharacterX();
    }

    private void FlipCharacterX()
    {
        float input = Input.GetAxis("Horizontal");

        if (input > 0 && (transform.position.x > xPosLastFrame))
        {
            // Moving to the right
            _spriteRenderer.flipX = false;
        }
        else if (input < 0 && (transform.position.x < xPosLastFrame))
        {
            // Moving to the left
            _spriteRenderer.flipX = true;
        }
        xPosLastFrame = transform.position.x;
    }

    private void OnTriggerEnter2D()
    {

        lightDeafult.SetActive(false);
        lightChamber.SetActive(true);

        CancelInvoke("ResetLights");

        // 3. Schedule the reset in 5 seconds
        Invoke("ResetLights", 5f);
    }

    private void ResetLights()
    {
        Debug.Log("5 seconds up! Resetting...");
        lightDeafult.SetActive(true);
        lightChamber.SetActive(false);
    }


}
