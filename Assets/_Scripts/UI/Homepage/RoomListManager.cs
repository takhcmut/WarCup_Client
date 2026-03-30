using System;
using System.Collections.Generic;
using System.Threading;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomListManager : MonoBehaviour
{
    [Header("Room List Elements")]
    [SerializeField] private Image roomListPanel;
    [SerializeField] private TMP_Text roomListText;
    [SerializeField] private Button roomButton;
    [SerializeField] private Transform gridContent;
    
    void OnEnable()
    {
        LoadRoomList();
    }

    private void OnDisable()
    {
        roomListText.gameObject.SetActive(false);
        roomListPanel.gameObject.SetActive(false);
    }

    public async void LoadRoomList()
    {
        List<HttpRoomResponse> rooms = await HttpApiManager.Instance.HttpRoomService.ListAllRooms(CancellationToken.None);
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
                    Button newRoomButton = Instantiate(roomButton, gridContent);
                    
                    newRoomButton.GetComponent<RoomButtonManager>().SetRoomId(room.Id);
                    newRoomButton.GetComponent<RoomButtonManager>().SetRoomName(room.Name);
                    newRoomButton.GetComponent<RoomButtonManager>().SetRoomAmount(room.Players.Count, room.MaxPlayers);
                    newRoomButton.GetComponent<RoomButtonManager>().SetRoomVisibility(room.RoomVisibility);
                }
            }
        }
    }
}
