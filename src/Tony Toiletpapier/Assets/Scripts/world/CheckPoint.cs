using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckPoint : MonoBehaviour
{
    private Animator animator;

    CheckpointQuestion CheckpointQuestion;

    private static Vector2 pointPosition;
    public static bool pointActive;
    public static CheckPoint instance;
    public static bool GiveQuestion = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;

        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        animator.SetBool("active", pointActive);
    }

    private void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            GiveQuestion = true;
            pointPosition = transform.position;
        }
    }

    public void respawnOnPoint()
    {
        if (pointActive && instance != null)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && pointActive)
        {
            player.transform.position = pointPosition;
        }
        else if (player != null && !pointActive)
        {
            CheckpointQuestion.QuestionDisplayed = false;
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
