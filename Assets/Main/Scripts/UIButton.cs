using UnityEngine;
using UnityEngine.iOS;
using UnityEngine.SceneManagement;

public class UIButton : MonoBehaviour
{

    [SerializeField] private string gameplayStartSceneName;
    [SerializeField] private GameObject pausePanel;
    private bool _isPaused = false;
    private void Start()
    {
        Time.timeScale = 1.0f;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void RestartLVL()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }
    public void StartGame()
    {
        SceneManager.LoadScene(gameplayStartSceneName);
        Time.timeScale = 1.0f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    public void TogglePause()
    {
        _isPaused = !_isPaused;

        if (pausePanel != null)
            pausePanel.SetActive(_isPaused);

        Time.timeScale = _isPaused ? 0f : 1f;

        Cursor.lockState = _isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = _isPaused;
    }

    public void ContinueGame()
    {
        _isPaused = false;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ExitGame()
    {
        UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
    public void NextLVL()
    {

    }

}
