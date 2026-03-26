using System;
using System.Xml.Serialization;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;

    [Header("Player Movement")]
    [SerializeField] private float moveSpeed = 6f; //its a private variable but we can edit it in the inspector because of serialize field attribute
    [SerializeField] private float jumpForce = 5;
    private float xInput;

    [Header("Collision Details")]
    [SerializeField] private float distanceToGround;
    [SerializeField] private bool isGrounded;

    [SerializeField] private bool facingForward = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); //get rigidbody component attached to the same game object as this script
        anim = GetComponentInChildren<Animator>(); //get animator component attached to the child game object of this game object
    }

    private void Update()
    {
        HandleMovement();
        HandleAnimation();
        HandleInput();
    }

    private void HandleAnimation()
    {
        bool isRunning = rb.linearVelocity.x != 0;

        anim.SetBool("isRunning", isRunning);
    }

    private void HandleInput()
    {
        xInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space)) // also getkeydown if only if key is pressed down initally, and getkeyup if only when key is released
        {
            Jump();
        }
    }
    private void HandleMovement()
    {
        if (rb.linearVelocityX > 0 && !facingForward)
        {
            rb.transform.localRotation = Quaternion.Euler(0, 0, 0);
            facingForward = true;
        }
        else if (rb.linearVelocityX < 0 && facingForward)   
        {
            rb.transform.localRotation = Quaternion.Euler(0, 180, 0);
            facingForward = false;
        }

        rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        anim.SetTrigger("Jump");
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -distanceToGround));
    }
}
