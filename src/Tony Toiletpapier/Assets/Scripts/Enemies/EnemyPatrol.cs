using UnityEngine;
using UnityEngine.EventSystems;

// Controls enemy back-and-forth patrol behavior with idle periods at endpoint
public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform righttEdge;

    [Header("Enemy")]
    [SerializeField] private Transform enemy;

    [Header("Movement parameters")]
    [SerializeField] private float speed;
    [SerializeField] private bool faceRightByDefault = true;
    private Vector3 initscale;
    private bool movingLeft;

    [Header("Enemy Idle")]
    [SerializeField] private float idleDuration; // How long enemy waits at each edge
    private float idleTimer;
    private bool isIdle = false;

    [Header("Enemy animator")]
    [SerializeField] private Animator anim;

    private void Awake()
    {
        //Store the initial scale
        if (enemy != null)
        {
            initscale = enemy.localScale;
        }
    }

    private void OnDisable()
    {
        if (anim != null)
        {
            anim.SetBool("moving", false);
        }
    }

    private void Update()
    {
        if (enemy == null || leftEdge == null || righttEdge == null)
            return;

        if (isIdle)
        {
            HandleIdleState();
            return;
        }
        // Handle movement logic based on current direction
        if (movingLeft)
        {
            if (enemy.position.x >= leftEdge.position.x)
                MoveInDirection(-1);
            else
                StartIdleState();
        }
        else
        {
            if (enemy.position.x <= righttEdge.position.x)
                MoveInDirection(1);
            else
                StartIdleState();
        }
    }

    private void StartIdleState()
    // Begin idle state and stop movement animation

    {
        isIdle = true;
        idleTimer = 0;

        if (anim != null)
        {
            anim.SetBool("moving", false);
        }
    }

    private void HandleIdleState()
    {
        // Track idle time and change direction when complete

        idleTimer += Time.deltaTime;
        if (idleTimer >= idleDuration)
        {
            isIdle = false;
            movingLeft = !movingLeft;
        }
    }

    private void MoveInDirection(int _direction)
    {
        if (enemy == null)
            return;

        if (anim != null)
        {
            anim.SetBool("moving", true);
        }

        float scaleX = faceRightByDefault ?
            Mathf.Abs(initscale.x) * _direction :
            Mathf.Abs(initscale.x) * -_direction;

        enemy.localScale = new Vector3(scaleX, initscale.y, initscale.z);

        // Move enemy position
        enemy.position = new Vector3(enemy.position.x + Time.deltaTime * _direction * speed,
                                    enemy.position.y,
                                    enemy.position.z);
    }
}
