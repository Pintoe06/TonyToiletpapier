using System;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rigidBody;

    // Movement properties
    [SerializeField] private float movementSpeed;
    [SerializeField] private float jumpForce;

    private float moveX;
    private bool isJumping;
    private bool isGrounded;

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
        isJumping = Input.GetKey(KeyCode.Space);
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
        if (isJumping && isGrounded)
        {
            rigidBody.linearVelocityY = jumpForce;
        }
    }

    private void ApplyVelocityCap()
    {
        rigidBody.linearVelocityY = Mathf.Clamp(rigidBody.linearVelocityY, -jumpForce, jumpForce);
    }
}
