using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
   private readonly List<Button> _playerCardButtons = new List<Button>();

   void OnEnable()
   {
      hostStartButton.onClick.AddListener(OnStartButtonClicked);
      hostLeaveButton.onClick.AddListener(OnLeaveButtonClicked);
      playerLeaveButton.onClick.AddListener(OnLeaveButtonClicked);

      if (HttpApiManager.Instance != null)
      {
         HttpApiManager.Instance.HttpRoomService.OnGetDetailsSuccess += UpdateRoomUI;
         HttpApiManager.Instance.HttpRoomService.OnLeaveSuccess += OnLeaveRoomSuccess;
         
         HttpApiManager.Instance.HttpRoomService.OnGetDetailsFailed += OnRoomEventFailed;
         HttpApiManager.Instance.HttpRoomService.OnLeaveFailed += OnRoomEventFailed;
         HttpApiManager.Instance.HttpRoomService.OnStartFailed += OnRoomEventFailed;
         HttpApiManager.Instance.HttpRoomService.OnChangeHostFailed += OnRoomEventFailed;
      }

      if (SocketApiManager.Instance != null)
      {
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedSuccess += ResetRoomUI;
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedFailed += OnRoomEventFailed;
         SocketApiManager.Instance.SocketLobbyService.OnStartLoadingLobby += DisableUI;
      }
      
      EnableUI();
   }

   void OnDisable()
   {
      hostStartButton.onClick.RemoveAllListeners();
      hostLeaveButton.onClick.RemoveAllListeners();
      playerLeaveButton.onClick.RemoveAllListeners();
      
      if (HttpApiManager.Instance != null)
      {
         HttpApiManager.Instance.HttpRoomService.OnGetDetailsSuccess -= UpdateRoomUI;
         HttpApiManager.Instance.HttpRoomService.OnLeaveSuccess -= OnLeaveRoomSuccess;
         
         HttpApiManager.Instance.HttpRoomService.OnGetDetailsFailed -= OnRoomEventFailed;
         HttpApiManager.Instance.HttpRoomService.OnLeaveFailed -= OnRoomEventFailed;
         HttpApiManager.Instance.HttpRoomService.OnStartFailed -= OnRoomEventFailed;
         HttpApiManager.Instance.HttpRoomService.OnChangeHostFailed -= OnRoomEventFailed;
      }
      
      if (SocketApiManager.Instance != null)
      {
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedSuccess -= ResetRoomUI;
         SocketApiManager.Instance.SocketRoomService.OnRoomMessageReceivedFailed -= OnRoomEventFailed;
         SocketApiManager.Instance.SocketLobbyService.OnStartLoadingLobby -= DisableUI;
      }
      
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
      
      for (int i = hostGridContent.transform.childCount - 1; i >= 0; i--)
      {
         Transform child = hostGridContent.transform.GetChild(i);
         DestroyImmediate(child.gameObject);
      }
      
      for (int i = playerGridContent.transform.childCount - 1; i >= 0; i--)
      {
         Transform child = playerGridContent.transform.GetChild(i);
         DestroyImmediate(child.gameObject);
      }
      
      List<HttpPlayerResponse> players = httpRoomResponse.Players;
      if (httpRoomResponse.Host.Id ==
          PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Id)
      {
         playerSide?.SetActive(false);
         hostSide?.SetActive(true);

         _playerCardButtons.Clear();
         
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
               
               Button playerCardButton = newPlayerCard.transform.Find("IsHostImage").GetComponent<Button>();
               playerCardButton.onClick.AddListener(() =>
               {
                  HttpChangeHostRequest httpChangeHostRequest = new HttpChangeHostRequest()
                  {
                     NewHostID = player.Id
                  };
                  HttpApiManager.Instance.HttpRoomService.ChangeHost(httpChangeHostRequest, httpRoomResponse.Id);
               });
               
               _playerCardButtons.Add(playerCardButton);
            }
         }
      }
      else
      {
         hostSide?.SetActive(false);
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

         _playerCardButtons.Clear();
      }
      
      EnableUI();
   }

   private void OnStartButtonClicked()
   {
      DisableUI();
      HttpApiManager.Instance.HttpRoomService.StartGame(_roomID);
   }

   private void OnLeaveButtonClicked()
   {      
      DisableUI();
      HttpApiManager.Instance.HttpRoomService.LeaveRoom(_roomID);
   }

   private void OnLeaveRoomSuccess()
   {
      DisableUI();
      _roomID = null;
      
      mainFrame.SetActive(true);
      gameObject.SetActive(false);
   }

   private void ResetRoomUI(string roomID)
   {
      HttpApiManager.Instance.HttpRoomService.GetRoomDetails(roomID);
      _roomID = roomID;
   }

   private void OnRoomEventFailed(string message)
   {
      notificationPopupCanvas.ShowPopUp(message);
      
      EnableUI();
   }
   
   private void DisableUI()
   {
      hostStartButton.interactable = false;
      hostLeaveButton.interactable = false;
      playerLeaveButton.interactable = false;
      
      foreach (Button button in _playerCardButtons)
      {
         button.interactable = false;
      }
   }

   private void EnableUI()
   {
      hostStartButton.interactable = true;
      hostLeaveButton.interactable = true;
      playerLeaveButton.interactable = true;
      
      foreach (Button button in _playerCardButtons)
      {
         button.interactable = true;
      }
   }
}
