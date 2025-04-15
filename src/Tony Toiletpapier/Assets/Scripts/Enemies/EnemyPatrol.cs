using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Patrol Points")]
    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform righttEdge;

    [Header("Enemy")]
    [SerializeField] private Transform enemy;

    [Header("Movement parameters")]
    [SerializeField] private float speed;
    [SerializeField] private bool faceRightByDefault = true; // Add this parameter
    private Vector3 initscale;
    private bool movingLeft;

    [Header("Enemy Idle")]
    [SerializeField] private float idleDuration;
    private float idleTimer;
    private bool isIdle = false;

    [Header("Enemy animator")]
    [SerializeField] private Animator anim;

    private void Awake()
    {
        initscale = enemy.localScale;
    }

    private void OnDisable()
    {
        anim.SetBool("moving", false);
    }

    private void Update()
    {
        if (isIdle)
        {
            HandleIdleState();
            return;
        }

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
    {
        isIdle = true;
        idleTimer = 0;
        anim.SetBool("moving", false);
    }

    private void HandleIdleState()
    {
        idleTimer += Time.deltaTime;

        if (idleTimer >= idleDuration)
        {
            isIdle = false;
            movingLeft = !movingLeft;
        }
    }

    private void MoveInDirection(int _direction)
    {
        anim.SetBool("moving", true);

        // Make sure scale matches the direction
        // If faceRightByDefault is true, then positive direction means positive scale
        // If faceRightByDefault is false, then positive direction means negative scale
        float scaleX = faceRightByDefault ?
            Mathf.Abs(initscale.x) * _direction :
            Mathf.Abs(initscale.x) * -_direction;

        enemy.localScale = new Vector3(scaleX, initscale.y, initscale.z);

        // Move the enemy
        enemy.position = new Vector3(enemy.position.x + Time.deltaTime * _direction * speed,
                                    enemy.position.y,
                                    enemy.position.z);
    }
}