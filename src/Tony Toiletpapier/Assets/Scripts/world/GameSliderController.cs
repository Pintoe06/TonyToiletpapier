using UnityEngine;
using UnityEngine.UI;

public class GameSliderController : MonoBehaviour
{
    [Header("Level Progress Settings")]
    public Transform player;
    public Transform levelStart;
    public Transform levelEnd;

    [Header("Progress Tracking")]
    public bool useXAxis = true;
    public bool useYAxis = false;
    public bool useZAxis = false;

    [Header("Slider Settings")]
    public Slider progressSlider;
    public float smoothSpeed = 2f;
    public bool smoothTransition = true;

    [Header("Visual Settings")]
    public Color normalColor = Color.white;
    public Color progressColor = Color.green;
    public Color completeColor = Color.red;

    private float totalDistance;
    private float currentProgress = 0f;
    private float displayProgress = 0f;
    private Image sliderFill;

    void Start()
    {
        FindMissingComponents();

        if (levelStart != null && levelEnd != null)
        {
            CalculateTotalDistance();
        }

        if (progressSlider != null)
        {
            progressSlider.minValue = 0f;
            progressSlider.maxValue = 1f;
            progressSlider.value = 0f;
        }

        UpdateSliderColor();
    }

    void Update()
    {
        if (player != null && levelStart != null && levelEnd != null)
        {
            UpdateProgress();
        }

        if (progressSlider != null && smoothTransition)
        {
            displayProgress = Mathf.Lerp(displayProgress, currentProgress, smoothSpeed * Time.deltaTime);
            progressSlider.value = displayProgress;
            UpdateSliderColor();
        }
    }

    void FindMissingComponents()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        if (progressSlider == null)
            progressSlider = GetComponent<Slider>();

        if (progressSlider == null)
            progressSlider = FindObjectOfType<Slider>();

        if (progressSlider != null && sliderFill == null)
            sliderFill = progressSlider.fillRect?.GetComponent<Image>();
    }

    void CalculateTotalDistance()
    {
        if (levelStart != null && levelEnd != null)
        {
            Vector3 startPos = GetRelevantPosition(levelStart.position);
            Vector3 endPos = GetRelevantPosition(levelEnd.position);
            totalDistance = Vector3.Distance(startPos, endPos);
        }
    }

    void UpdateProgress()
    {
        Vector3 playerPos = GetRelevantPosition(player.position);
        Vector3 startPos = GetRelevantPosition(levelStart.position);

        float distanceTraveled = Vector3.Distance(startPos, playerPos);

        currentProgress = Mathf.Clamp01(distanceTraveled / totalDistance);

        if (!smoothTransition && progressSlider != null)
        {
            progressSlider.value = currentProgress;
            displayProgress = currentProgress;
            UpdateSliderColor();
        }
    }

    Vector3 GetRelevantPosition(Vector3 position)
    {
        float x = useXAxis ? position.x : 0f;
        float y = useYAxis ? position.y : 0f;
        float z = useZAxis ? position.z : 0f;

        return new Vector3(x, y, z);
    }

    void UpdateSliderColor()
    {
        if (sliderFill != null)
        {
            float progressToUse = smoothTransition ? displayProgress : currentProgress;

            if (progressToUse >= 1f)
            {
                sliderFill.color = completeColor;
            }
            else if (progressToUse > 0f)
            {
                sliderFill.color = Color.Lerp(normalColor, progressColor, progressToUse);
            }
            else
            {
                sliderFill.color = normalColor;
            }
        }
    }

    public void SetProgress(float progress)
    {
        currentProgress = Mathf.Clamp01(progress);
        if (!smoothTransition && progressSlider != null)
        {
            progressSlider.value = currentProgress;
            displayProgress = currentProgress;
            UpdateSliderColor();
        }
    }

    public float GetProgress()
    {
        return currentProgress;
    }

    public float GetProgressPercentage()
    {
        return currentProgress * 100f;
    }

    public bool IsLevelComplete()
    {
        return currentProgress >= 1f;
    }

    public void ResetProgress()
    {
        currentProgress = 0f;
        displayProgress = 0f;
        if (progressSlider != null)
            progressSlider.value = 0f;
        UpdateSliderColor();
    }

    public void SetupLevelBounds(Transform start, Transform end)
    {
        levelStart = start;
        levelEnd = end;
        CalculateTotalDistance();
    }

    public void SetPlayer(Transform playerTransform)
    {
        player = playerTransform;
    }

    void OnDrawGizmos()
    {
        if (levelStart != null && levelEnd != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(levelStart.position, 0.5f);

            Gizmos.color = Color.red;
            Gizmos.DrawSphere(levelEnd.position, 0.5f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(levelStart.position, levelEnd.position);
        }

        if (player != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(player.position, 0.3f);
        }
    }
}