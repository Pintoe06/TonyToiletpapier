using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    public void StartSpel()
    {
        // Ga naar begin verhaal scene
        SceneManager.LoadScene("BeginVerhaal");
    }

    public void OpenSpeluitleg()
    {
        // Ga naar how to play scene
        SceneManager.LoadScene("HowToPlay");
    }

    public void OpenRanglijst()
    {
        // Ga naar leaderboard scene
        SceneManager.LoadScene("LeaderBoard");
    }

    public void StartLevelEen()
    {
        // Ga naar sample scene (level een)
        SceneManager.LoadScene("SampleScene");
    }
}