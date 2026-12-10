using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameMenu : MonoBehaviour
{
    [Header("UI 패널 연결")]
    public GameObject settingsPanel;

    [Header("Stage Scenes")]
    public string stageSelectSceneName = "Stage Scenes";

    private bool isMenuOpen = false;

    public void ToggleSettings()
    {
        isMenuOpen = !isMenuOpen;
        settingsPanel.SetActive(isMenuOpen);
        Time.timeScale = isMenuOpen ? 0f : 1f;
    }

    public void GoToStageSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(stageSelectSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("게임 종료 실행됨");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}