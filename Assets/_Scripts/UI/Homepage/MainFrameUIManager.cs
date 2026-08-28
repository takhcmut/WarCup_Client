using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class MainFrameUIManager : MonoBehaviour
{
    [Header("Main Button")]
    [SerializeField] private Button createRoomButton;
    [SerializeField] private Button randomButton;
    [SerializeField] private Button joinButton;
    [SerializeField] private Button signOutButton;

    [Header("Frame")]
    [SerializeField] private GameObject createFrame;
    [SerializeField] private GameObject randomFrame;
    [SerializeField] private GameObject joinFrame;

    void OnEnable()
    {
        createRoomButton.onClick.AddListener(OnCreateButtonClicked);
        randomButton.onClick.AddListener(OnRandomButtonClicked);
        joinButton.onClick.AddListener(OnJoinButtonClicked);
        signOutButton.onClick.AddListener(SignOut);
    }

    void OnDisable()
    {
        createRoomButton.onClick.RemoveAllListeners();
        randomButton.onClick.RemoveAllListeners();
        joinButton.onClick.RemoveAllListeners();
        signOutButton.onClick.RemoveAllListeners();
    }

    private void OnCreateButtonClicked()
    {
        ShowFrame(createFrame);
    }

    private void OnRandomButtonClicked()
    {
        ShowFrame(randomFrame);
    }

    private void OnJoinButtonClicked()
    {
        ShowFrame(joinFrame);
    }

    private void ShowFrame(GameObject frame)
    {
        frame.SetActive(true);
        gameObject.SetActive(false);
    }
    
    private async void SignOut()
    {
        var playerInfo = PlayerInformationManager.Instance;
        
        if (playerInfo != null && playerInfo.AuthInformationManager != null)
        {
            var authInfoManager = playerInfo.AuthInformationManager;
            if (authInfoManager.HasJwt())
            {
                var token = authInfoManager.PlayerAuthInformation.Token;
                var httpAuthService = HttpApiManager.Instance.HttpAuthService;

                await httpAuthService.LogOut(new HttpLogOutRequest
                {
                    Token = token
                });
            }
        }

        await SceneEventManager.RequestSceneLoad("Login");
    }
}
