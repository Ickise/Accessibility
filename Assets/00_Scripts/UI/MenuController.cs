using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _quitButton;
    [SerializeField] private Button _applyButton;

    [SerializeField] private GameObject _mainMenuPanel;
    [SerializeField] private GameObject _settingsPanel;
    
    private void Start()
    {
        _mainMenuPanel.SetActive(true);
        _settingsPanel.SetActive(false);
        
        _playButton.onClick.AddListener(OnPlayClicked);
        _settingsButton.onClick.AddListener(OnSettingsClicked);
        _quitButton.onClick.AddListener(OnQuitClicked);
        _applyButton.onClick.AddListener(CloseSettings);
    }
    
    private void OnPlayClicked()
    {
     //   UnityEngine.SceneManagement.SceneManager.LoadScene("Game");
    }
    
    private void OnSettingsClicked()
    {
        _mainMenuPanel.SetActive(false);
        _settingsPanel.SetActive(true);
    }
    
    private void OnQuitClicked()
    {
        Application.Quit();
    }
    
    private void CloseSettings()
    {
        _mainMenuPanel.SetActive(true);
        _settingsPanel.SetActive(false);
    }
}
