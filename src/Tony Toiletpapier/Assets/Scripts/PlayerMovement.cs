using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rigidBody;

    // Movement properties
    [SerializeField] private float movementSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private int jumps;

    private int jumpCounter = 0;
    private float moveX;
    private bool isJumping;
    private bool isGrounded;
    private bool canJump;

    // Collision properties
    [SerializeField] private Vector2 boxCastSize;
    [SerializeField] private float rayCastDistance;
    [SerializeField] private LayerMask groundLayer;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Debug.DrawRay(transform.position, -transform.up * rayCastDistance, Color.red);
        HandleMovement();
        Debug.Log(jumpCounter);
    }
     
    private void HandleMovement()
    {
        HandleInput();
        ApplyMovement();
        isGrounded = Physics2D.Raycast(transform.position, -transform.up, rayCastDistance, groundLayer); 
    }

    private void HandleInput()
    {
        moveX = Input.GetAxisRaw("Horizontal");
        isJumping = Input.GetKeyDown(KeyCode.Space);
        isGrounded = Physics2D.Raycast(transform.position, -transform.up, rayCastDistance, groundLayer);
    }

    private void ApplyMovement()
    {
        Walk();
        Jump();
        ApplyVelocityCap();
    }

    private void Walk()
    {
        rigidBody.linearVelocityX = moveX * movementSpeed;
    }

    private void Jump()
    {

        if (isGrounded && canJump == false) { 
            jumpCounter = 0;
            canJump = true;
        }
        if (!isGrounded) { canJump = false; }

        if (isJumping && jumpCounter < jumps)
        {
            jumpCounter++;
            rigidBody.linearVelocityY = jumpForce;
        }
    }

    private void ApplyVelocityCap()
    {
        rigidBody.linearVelocityY = Mathf.Clamp(rigidBody.linearVelocityY, -jumpForce, jumpForce);
    }
}
 