using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class JoinFrameUIManager : MonoBehaviour
{
    [Header("Join Frame")]
    [SerializeField] private TMP_InputField roomIdInputField;
    [SerializeField] private Button reloadButton;
    [SerializeField] private Button findButton;
    
    [Header("Popup")]
    [SerializeField] private PopupManager notificationPopupCanvas;
    
    [Header("Main frame navigate")]
    [SerializeField] private GameObject mainFrame;
    [SerializeField] private Button backButton;
    
    [Header("Room List")]
    [SerializeField] private RoomListManager roomListManager;
    
    [Header("Room frame navigate")]
    [SerializeField] private RoomFrameUIManager roomFrameUI;
    
    void Start()
    {
        findButton.onClick.AddListener(OnFindButtonClicked);
        reloadButton.onClick.AddListener(OnReloadButtonClicked);
        backButton.onClick.AddListener(OnBackButtonClicked);

        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinSuccess += OnJoinHttpRoomSuccess;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed += OnListAllHttpRoomsFailed;
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed += OnJoinHttpRoomFailed; 
        }
    }
    
    void OnDestroy()
    {
        findButton.onClick.RemoveAllListeners();
        reloadButton.onClick.RemoveAllListeners();
        backButton.onClick.RemoveAllListeners();
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinSuccess -= OnJoinHttpRoomSuccess;
            HttpApiManager.Instance.HttpRoomService.OnListAllFailed -= OnListAllHttpRoomsFailed;
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed -= OnJoinHttpRoomFailed; 
        }
    }
    
    private void OnBackButtonClicked()
    {
        mainFrame.SetActive(true);
        gameObject.SetActive(false);
    }
    
    private void OnListAllHttpRoomsFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
    }

    private void OnJoinHttpRoomFailed(string message)
    {
        notificationPopupCanvas.ShowPopUp(message);
    }

    private void OnJoinHttpRoomSuccess(HttpRoomResponse response)
    {
        roomFrameUI.gameObject.SetActive(true);
        gameObject.SetActive(false);
    }

    private void OnFindButtonClicked()
    {
        
    }

    private void OnReloadButtonClicked()
    {
        roomListManager.LoadRoomList();
    }
}
