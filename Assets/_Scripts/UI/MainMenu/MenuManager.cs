using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingMenu;

    [SerializeField] private Button resume;
    [SerializeField] private Button setting;
    [SerializeField] private Button help;
    [SerializeField] private Button leaveMatch;
    [SerializeField] private Button exitGame;
    [SerializeField] private Button backToMainMenuButton;
    
    [SerializeField] private Slider mainVolumn;
    [SerializeField] private Slider bgmVolumn;
    [SerializeField] private Slider sfxVolumn;

    void Start()
    {
        mainVolumn.value = AudioListener.volume;
        bgmVolumn.value = GlobalAudioManager.Instance.CurrentMaxBGMVolume;
        //sfx volumn config
    }
    
    void OnEnable()
    {
        resume?.onClick.AddListener(OnResumeClicked);
        setting?.onClick.AddListener(OnSettingClicked);
        help?.onClick.AddListener(OnHelpClicked);
        leaveMatch?.onClick.AddListener(OnLeaveMatchClicked);
        exitGame?.onClick.AddListener(OnExitGameClicked);
        
        backToMainMenuButton?.onClick.AddListener(OnBackToButtonButtonClicked);
        
        mainVolumn.onValueChanged.AddListener(OnMainVolumeChanged);
        bgmVolumn.onValueChanged.AddListener(OnBGMVolumeChanged);
        sfxVolumn.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    void OnDisable()
    {
        resume?.onClick.RemoveAllListeners();
        setting?.onClick.RemoveAllListeners();
        help?.onClick.RemoveAllListeners();
        leaveMatch?.onClick.RemoveAllListeners();
        exitGame?.onClick.RemoveAllListeners();
        
        backToMainMenuButton?.onClick.RemoveAllListeners();
        
        mainVolumn.onValueChanged.RemoveAllListeners();
        bgmVolumn.onValueChanged.RemoveAllListeners();
        sfxVolumn.onValueChanged.RemoveAllListeners();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (mainMenu.activeSelf)
            {
                HideMainMenu();
            }
            else
            {
                ShowMainMenu();
            }
        }
    }

    public void ShowMainMenu()
    {
        mainMenu.SetActive(true);
        settingMenu.SetActive(false);
    }

    public void HideMainMenu()
    {
        mainMenu.SetActive(false);
        settingMenu.SetActive(false);
    }
    
    private void OnBackToButtonButtonClicked()
    {
        ShowMainMenu();
    }

    private void OnResumeClicked()
    {
        HideMainMenu();
    }

    private void OnSettingClicked()
    {
        HideMainMenu();
        settingMenu.SetActive(true);
    }

    private void OnHelpClicked()
    {

    }

    private void OnLeaveMatchClicked()
    {
        HideMainMenu();
        SceneEventManager.RequestSceneLoad("Homepage");
        PlayerInformationManager.Instance.InGameInformationManager.ClearPlayerInGameInformation();
    }

    private void OnExitGameClicked()
    {
        HideMainMenu();
        Application.Quit();
    }

    private void OnMainVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }

    private void OnBGMVolumeChanged(float value)
    {
        if (GlobalAudioManager.Instance != null)
        {
            GlobalAudioManager.Instance.MusicSource.volume = value;
            GlobalAudioManager.Instance.CurrentMaxBGMVolume = value;
        }
    }
    
    private void OnSFXVolumeChanged(float value)
    {
        
    }
}
