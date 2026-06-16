using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class LevelSelector : MonoBehaviour
{
    [SerializeField] private List<GameObject> _panels;
    [SerializeField] private List<Button> _workingButtonsPanel1;
    [SerializeField] private List<Button> _nonWorkingButtonsPanel1;
    [SerializeField] private List<Button> _workingButtonsPanel2;
    [SerializeField] private List<Button> _nonWorkingButtonsPanel2;
    [SerializeField] private List<Button> _workingButtonsPanel3;
    [SerializeField] private List<Button> _nonWorkingButtonsPanel3;
    [SerializeField] private List<Button> _workingButtonsPanel4;
    [SerializeField] private List<Button> _nonWorkingButtonsPanel4;

    private int _highestLevelReached;
    private int _activePanelIndex;


    private void Start()
    {
        _highestLevelReached = PlayerPrefs.GetInt("HighestLevelReached", 1);
        _activePanelIndex = PlayerPrefs.GetInt("ActivePanelIndex", 0);

        UpdateLevelButtons();
        UpdateActivePanel();
    }

    private void UpdateLevelButtons()
    {
        List<List<Button>> workingButtonsPanels = new List<List<Button>> { _workingButtonsPanel1, _workingButtonsPanel2, _workingButtonsPanel3, _workingButtonsPanel4 };
        List<List<Button>> nonWorkingButtonsPanels = new List<List<Button>> { _nonWorkingButtonsPanel1, _nonWorkingButtonsPanel2, _nonWorkingButtonsPanel3, _nonWorkingButtonsPanel4 };

        for (int panelIndex = 0; panelIndex < workingButtonsPanels.Count; panelIndex++)
        {
            List<Button> workingButtons = workingButtonsPanels[panelIndex];
            List<Button> nonWorkingButtons = nonWorkingButtonsPanels[panelIndex];

            for (int i = 0; i < workingButtons.Count; i++)
            {
                workingButtons[i].gameObject.SetActive(false);
                nonWorkingButtons[i].gameObject.SetActive(true);
            }

            for (int i = 0; i < _highestLevelReached - 1; i++)
            {
                int levelIndex = i + 2;

                if (panelIndex == 0 && levelIndex >= 2 && levelIndex <= 10)
                {
                    int buttonIndex = levelIndex - 2;
                    if (buttonIndex < workingButtons.Count && buttonIndex < nonWorkingButtons.Count)
                    {
                        workingButtons[buttonIndex].gameObject.SetActive(true);
                        nonWorkingButtons[buttonIndex].gameObject.SetActive(false);
                    }
                }
                else if (panelIndex == 1 && levelIndex >= 11 && levelIndex <= 20)
                {
                    int buttonIndex = levelIndex - 11;
                    if (buttonIndex < workingButtons.Count && buttonIndex < nonWorkingButtons.Count)
                    {
                        workingButtons[buttonIndex].gameObject.SetActive(true);
                        nonWorkingButtons[buttonIndex].gameObject.SetActive(false);
                    }
                }
                else if (panelIndex == 2 && levelIndex >= 21 && levelIndex <= 30)
                {
                    int buttonIndex = levelIndex - 21;
                    if (buttonIndex < workingButtons.Count && buttonIndex < nonWorkingButtons.Count)
                    {
                        workingButtons[buttonIndex].gameObject.SetActive(true);
                        nonWorkingButtons[buttonIndex].gameObject.SetActive(false);
                    }
                }
                else if (panelIndex == 3 && levelIndex >= 31 && levelIndex <= 40)
                {
                    int buttonIndex = levelIndex - 31;
                    if (buttonIndex < workingButtons.Count && buttonIndex < nonWorkingButtons.Count)
                    {
                        workingButtons[buttonIndex].gameObject.SetActive(true);
                        nonWorkingButtons[buttonIndex].gameObject.SetActive(false);
                    }
                }
            }
        }
    }

    private void UpdateActivePanel()
    {
        for (int i = 0; i < _panels.Count; i++)
        {
            _panels[i].SetActive(i == _activePanelIndex);
        }
    }

    public void ShowPreviousPanel()
    {
        _activePanelIndex = (_activePanelIndex - 1 + _panels.Count) % _panels.Count;
        PlayerPrefs.SetInt("ActivePanelIndex", _activePanelIndex);
        UpdateActivePanel();
    }

    public void ShowNextPanel()
    {
        _activePanelIndex = (_activePanelIndex + 1) % _panels.Count;
        PlayerPrefs.SetInt("ActivePanelIndex", _activePanelIndex);
        UpdateActivePanel();
    }
}
