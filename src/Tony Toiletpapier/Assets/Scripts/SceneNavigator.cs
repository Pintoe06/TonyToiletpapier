using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneNavigator : MonoBehaviour
{
    public void LoadLeaderboard()
    {
        SceneManager.LoadScene("leaderboard");
    }

    public void StartGame()
    {
        SceneManager.LoadScene("lvl0");
    }

    public void OpenGameExplanation()
    {
        SceneManager.LoadScene("GameExplenation");
    }

    public void LoadMainGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}