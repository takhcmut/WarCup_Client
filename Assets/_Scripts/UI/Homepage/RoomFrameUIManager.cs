using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;

public class RoomFrameUIManager : MonoBehaviour
{
   [Header("Room Frame")]
   [SerializeField] private TMP_Text roomNameText;
   [SerializeField] private TMP_Text roomIDText;
   [SerializeField] private TMP_Text maxPlayersTitle;
   
   [Header("Popup")]
   [SerializeField] private PopupManager notificationPopupCanvas;
   
   [Header("Main frame navigate")]
   [SerializeField] private GameObject mainFrame;

   [Header("Grid Content")]
   [SerializeField] private Image playerCard;
   [SerializeField] private Sprite hostIcon;
   [SerializeField] private Sprite transferIcon;
   
   [Header("Host side frame")]
   [SerializeField] private GameObject hostSide;
   [SerializeField] private Transform hostGridContent;
   [SerializeField] private Button hostStartButton;
   [SerializeField] private Button hostLeaveButton;
   
   [Header("Player side frame")]
   [SerializeField] private GameObject playerSide;
   [SerializeField] private Transform playerGridContent;
   [SerializeField] private Button playerLeaveButton;

   private string _roomID;

   void Start()
   {
      hostStartButton.onClick.AddListener(OnStartButtonClicked);
      hostLeaveButton.onClick.AddListener(OnLeaveButtonClicked);
      playerLeaveButton.onClick.AddListener(OnLeaveButtonClicked);

      if (HttpApiManager.Instance != null)
      {
         HttpApiManager.Instance.HttpRoomService.OnGetDetailsSuccess += UpdateRoomUI;
         
         HttpApiManager.Instance.HttpRoomService.OnGetDetailsFailed += OnGetRoomDetailsFailed;
         HttpApiManager.Instance.HttpRoomService.OnLeaveSuccess += OnLeaveRoomSuccess;
         HttpApiManager.Instance.HttpRoomService.OnLeaveFailed += OnLeaveRoomFailed;
         HttpApiManager.Instance.HttpRoomService.OnStartFailed += OnStartGameFailed;

         HttpApiManager.Instance.HttpRoomService.OnCreateSuccess += OnCreateOrJoinRoomSuccess;
         HttpApiManager.Instance.HttpRoomService.OnJoinSuccess += OnCreateOrJoinRoomSuccess;
      }

      if (SocketApiManager.Instance != null)
      {
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedSuccess += ResetRoomUI;
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedFailed += OnRoomReceivedFailed;
      }
   }

   void OnDestroy()
   {
      hostStartButton.onClick.RemoveAllListeners();
      hostLeaveButton.onClick.RemoveAllListeners();
      playerLeaveButton.onClick.RemoveAllListeners();
      
      if (HttpApiManager.Instance != null)
      {
         HttpApiManager.Instance.HttpRoomService.OnGetDetailsSuccess -= UpdateRoomUI;
         
         HttpApiManager.Instance.HttpRoomService.OnLeaveSuccess -= OnLeaveRoomSuccess;
         HttpApiManager.Instance.HttpRoomService.OnLeaveFailed -= OnLeaveRoomFailed;
         HttpApiManager.Instance.HttpRoomService.OnStartFailed -= OnStartGameFailed;
         
         HttpApiManager.Instance.HttpRoomService.OnCreateSuccess -= OnCreateOrJoinRoomSuccess;
         HttpApiManager.Instance.HttpRoomService.OnJoinSuccess -= OnCreateOrJoinRoomSuccess;
      }
      
      if (SocketApiManager.Instance != null)
      {
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedSuccess -= ResetRoomUI;
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedFailed -= OnRoomReceivedFailed;
      }
   }

   void OnDisable()
   {
      hostSide.SetActive(false);
      playerSide.SetActive(false);
   }

   private void UpdateRoomUI(HttpRoomResponse response)
   {
      string dataJson = JsonConvert.SerializeObject(response.Data);
      HttpRoomResponse httpRoomResponse = JsonConvert.DeserializeObject<HttpRoomResponse>(dataJson);

      roomNameText.text = httpRoomResponse.Name;
      maxPlayersTitle.text = $"Max: {httpRoomResponse.MaxPlayers}";
      roomIDText.text = $"ID: {httpRoomResponse.Id}";
      
      List<HttpPlayerResponse> players = httpRoomResponse.Players;
      if (httpRoomResponse.Host.Id ==
          PlayerInformationManager.Instance.PlayerAuthInformation.Id)
      {
         hostSide?.SetActive(true);

         for (int i = hostGridContent.transform.childCount - 1; i >= 0; i--)
         {
            Transform child = hostGridContent.transform.GetChild(i);
            Destroy(child.gameObject);
         }

         foreach (HttpPlayerResponse player in players)
         {
            Image newPlayerCard = Instantiate(playerCard, hostGridContent);
            
            newPlayerCard.transform.Find("PlayerName").GetComponent<TMP_Text>().text = player.Username;
            if (player.Id == httpRoomResponse.Host.Id)
            {
               newPlayerCard.transform.Find("IsHostImage").GetComponent<Image>().sprite = hostIcon;
            }
            else
            {
               newPlayerCard.transform.Find("IsHostImage").GetComponent<Image>().sprite = transferIcon;
               newPlayerCard.transform.Find("IsHostImage").GetComponent<Button>().onClick.AddListener(
                  () =>
                  {
                     HttpChangeHostRequest httpChangeHostRequest = new HttpChangeHostRequest()
                     {
                        NewHostID = player.Id
                     };
                     HttpApiManager.Instance.HttpRoomService.ChangeHost(httpChangeHostRequest, httpRoomResponse.Id);
                  });
            }
         }
      }
      else
      {
         playerSide?.SetActive(true);
         
         for (int i = playerGridContent.transform.childCount - 1; i >= 0; i--)
         {
            Transform child = playerGridContent.transform.GetChild(i);
            Destroy(child.gameObject);
         }
         
         foreach (HttpPlayerResponse player in players)
         {
            Image newPlayerCard = Instantiate(playerCard, playerGridContent);

            newPlayerCard.transform.Find("PlayerName").GetComponent<TMP_Text>().text = player.Username;
            if (player.Id == httpRoomResponse.Host.Id)
            {
               newPlayerCard.transform.Find("IsHostImage").GetComponent<Image>().sprite = hostIcon;
            }
         }
      }
   }

   private void OnStartButtonClicked()
   {
      HttpApiManager.Instance.HttpRoomService.StartGame(_roomID);
   }

   private void OnLeaveButtonClicked()
   {
      HttpApiManager.Instance.HttpRoomService.LeaveRoom(_roomID);
   }

   private void OnLeaveRoomSuccess()
   {
      _roomID = null;
      mainFrame.SetActive(true);
      gameObject.SetActive(false);
   }

   private void OnLeaveRoomFailed(string message)
   {
      notificationPopupCanvas.ShowPopUp(message);
   }

   private void OnStartGameFailed(string message)
   {
      notificationPopupCanvas.ShowPopUp(message);
   }

   private void OnRoomReceivedFailed(string message)
   {
      notificationPopupCanvas.ShowPopUp(message);
   }

   private void ResetRoomUI()
   {
      HttpApiManager.Instance.HttpRoomService.GetRoomDetails(_roomID);
   }

   private void OnGetRoomDetailsFailed(string message)
   {
      notificationPopupCanvas.ShowPopUp(message);
   }

   private void OnCreateOrJoinRoomSuccess(HttpRoomResponse response)
   {
      string dataJson = JsonConvert.SerializeObject(response.Data);
      HttpRoomResponse room = JsonConvert.DeserializeObject<HttpRoomResponse>(dataJson);
      
      _roomID = room.Id;
      
      ResetRoomUI();
   }
}
