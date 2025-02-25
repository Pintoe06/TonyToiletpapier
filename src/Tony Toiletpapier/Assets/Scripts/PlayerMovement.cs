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

    // Collision properties
    [SerializeField] private Vector2 boxCastSize;
    [SerializeField] private float boxCastDistance;
    [SerializeField] private LayerMask groundLayer;

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        HandleMovement();
    }
     
    private void HandleMovement()
    {
        HandleInput();
        ApplyMovement();
    }

    private void HandleInput()
    {
        moveX = Input.GetAxis("Horizontal");
        isJumping = Input.GetKey(KeyCode.Space);
    }

    private void ApplyMovement()
    {
        Walk();
        Jump();
    }

    private void Walk()
    {
        rigidBody.linearVelocityX = moveX * movementSpeed;
    }

    private void Jump()
    {
        if (isJumping && IsGrounded())
        {
            rigidBody.linearVelocityY = jumpForce;
        }
    }

    private bool IsGrounded()
    {
        bool collisionWithGroundLayer = Physics2D.BoxCast(transform.position, boxCastSize, 0, -transform.up, boxCastDistance, groundLayer);
        return collisionWithGroundLayer;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position-transform.up * boxCastDistance, boxCastSize);
    }
}
