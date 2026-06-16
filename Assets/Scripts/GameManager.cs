using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void SetToLeaderboard(int value);

    [DllImport("__Internal")]
    private static extern void ShowAdvNextLevel();
    
    [DllImport("__Internal")]
    private static extern void ShowAdvRestartLevel();

    private int _currentSceneIndex;

    private void Start()
    {
        _currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        InitializeLeaderboard();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PlayerPrefs.DeleteAll();
        }
    }

    private void InitializeLeaderboard()
    {
        int highestLevelReached = PlayerPrefs.GetInt("HighestLevelReached", 1);
        SetToLeaderboard(highestLevelReached);
    }

    private void UpdateLeaderboard(int newLevel)
    {
        int highestLevelReached = PlayerPrefs.GetInt("HighestLevelReached", 1);

        if (newLevel > highestLevelReached)
        {
            PlayerPrefs.SetInt("HighestLevelReached", newLevel);
            SetToLeaderboard(newLevel);
        }
    }


    public void RestartLevel()
    {
        ShowAdvRestartLevel();
    }

    public void RestartLevelBtn()
    {
        SceneManager.LoadScene(_currentSceneIndex);
    }

    public void NextLevel()
    {
        ShowAdvNextLevel();
    }

    public void NextLevelBtn()
    {
        _currentSceneIndex++;
        SceneManager.LoadScene(_currentSceneIndex);
        UpdateLeaderboard(_currentSceneIndex);

        int highestLevelReached = PlayerPrefs.GetInt("HighestLevelReached", 1);

        if (_currentSceneIndex > highestLevelReached)
        {
            PlayerPrefs.SetInt("HighestLevelReached", _currentSceneIndex);
        }

        int activePanelIndex = (_currentSceneIndex - 1) / 10;
        PlayerPrefs.SetInt("ActivePanelIndex", activePanelIndex);
    }

    public void ChooseLevel(int number)
    {
        SceneManager.LoadScene(number);
    }

    public void GoToHome()
    {
        SceneManager.LoadScene(0);
    }
}
