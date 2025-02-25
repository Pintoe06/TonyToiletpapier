using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rigidBody;
    [SerializeField] private float speed;
    private Vector2 moveX;
    private Vector2 moveY;
    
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
        moveX = new Vector2(Input.GetAxis("Horizontal") * speed, rigidBody.linearVelocity.y);
        rigidBody.linearVelocity = moveX;

        if (Input.GetKey(KeyCode.Space)) 
        {
            moveY = new Vector2(rigidBody.linearVelocity.x, speed);
            rigidBody.linearVelocity = moveY;
        }
    }
}
