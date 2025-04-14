using UnityEngine;
using UnityEngine.EventSystems;

public class EnemyPatrol : MonoBehaviour
{
    [Header ("Patrol Points")] 
    [SerializeField] private Transform leftEdge;
    [SerializeField] private Transform righttEdge;

    [Header("Enemy")]
    [SerializeField] private Transform enemy;


    [Header("Movement parameters")]
    [SerializeField] private float speed;
    private Vector3 initscale;
    private bool movingLeft;

    [Header("Enemy Idler")]
    [SerializeField]private float idleDuration;
    private float idleTimer;


    [Header("Enemy animator")]
    [SerializeField]private Animator anim;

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
        if (movingLeft)
        {
            if (enemy.position.x >= leftEdge.position.x)
                MoveInDirection(-1);
            else
            {
                DirectionChange();
            }
        }
        else
        {
            if (enemy.position.x <= righttEdge.position.x)
            MoveInDirection(1);
            else
            {
                DirectionChange();
            }
        }
    }
    private void DirectionChange()
    {
        idleTimer = Time.deltaTime; 
        anim.SetBool("moving", false);
        if (idleTimer > idleDuration)
            movingLeft = !movingLeft;
    }
    private void MoveInDirection(int _direction)
    {
        idleTimer = 0;
        anim.SetBool("moving", true);
    enemy.localScale = new Vector3(Mathf.Abs (initscale.x) * _direction,
    initscale.y, initscale.z);
        enemy.position = new Vector3(enemy.position.x + Time.deltaTime * _direction * speed, enemy.position.y, enemy.position.z); 
    }
}