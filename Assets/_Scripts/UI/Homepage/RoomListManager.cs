using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomListManager : MonoBehaviour
{
    [Header("Room List Elements")]
    [SerializeField] private Image roomListPanel;
    [SerializeField] private TMP_Text roomListText;
    [SerializeField] private RoomButtonManager roomButton;
    [SerializeField] private Transform gridContent;
    
    private readonly List<RoomButtonManager> _roomButtons = new List<RoomButtonManager>();
    
    void OnEnable()
    {
        LoadRoomList();

        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed += EnableUI;
        }
        
        EnableUI("");
    }

    void OnDisable()
    {
        roomListText.gameObject.SetActive(false);
        roomListPanel.gameObject.SetActive(false);
        
        if (HttpApiManager.Instance != null)
        {
            HttpApiManager.Instance.HttpRoomService.OnJoinFailed -= EnableUI;
        }
    }

    public async void LoadRoomList()
    {
        roomListText.gameObject.SetActive(false);
        roomListPanel.gameObject.SetActive(false);
        
        _roomButtons.Clear();
        
        List<HttpRoomResponse> rooms = await HttpApiManager.Instance.HttpRoomService.ListAllRooms(CancellationToken.None);
        
        for (int i = gridContent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = gridContent.transform.GetChild(i);
            DestroyImmediate(child.gameObject);
        }
        
        if (rooms.Count == 0)
        {
            roomListText.gameObject.SetActive(true);
        }
        else
        {
            roomListPanel.gameObject.SetActive(true);
            foreach (HttpRoomResponse room in rooms)
            {
                if (room.RoomStatus == RoomStatus.WAITING)
                {
                    RoomButtonManager newRoomButton = Instantiate(roomButton, gridContent);
                    
                    newRoomButton.SetRoomId(room.Id);
                    newRoomButton.SetRoomName(room.Name);
                    newRoomButton.SetRoomAmount(room.Players.Count, room.MaxPlayers);
                    newRoomButton.SetRoomVisibility(room.RoomVisibility);
                    
                    newRoomButton.GetComponent<Button>().onClick.AddListener(() =>
                    {
                        DisableUI();
                        newRoomButton.SetOnPopupClosedCallback(OnPasswordPopupClose);
                    });
                    
                    _roomButtons.Add(newRoomButton);
                }
            }
        }
    }
    
    public void DisableUI()
    {
        foreach (RoomButtonManager button in _roomButtons)
        {
            button.GetComponent<Button>().interactable = false;
        }
    }

    public void EnableUI(string message)
    {
        foreach (RoomButtonManager button in _roomButtons)
        {
            button.GetComponent<Button>().interactable = true;
        }
    }

    private void OnPasswordPopupClose()
    {
        EnableUI("");
    }
}
