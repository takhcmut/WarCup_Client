using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using Image = UnityEngine.UI.Image;

public class RoomButtonManager : MonoBehaviour
{
    [SerializeField] private Sprite privateImage;
    [SerializeField] private PasswordPopupManager passwordPopup;
    
    private string _roomId;
    private Image _accessImage;
    private TMP_Text _roomName;
    private TMP_Text _roomAmount;
    private RoomVisibility _roomVisibility;

    private event Action _onPasswordPopupClose;
    
    private void Awake()
    {
        _accessImage = transform.Find("Access").GetComponent<Image>();
        _roomName = transform.Find("Name").GetComponent<TMP_Text>();
        _roomAmount = transform.Find("Player").GetComponent<TMP_Text>();
    }

    void OnEnable()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnRoomButtonClicked);
    }

    void OnDisable()
    {
        Button button = GetComponent<Button>();
        button.onClick.RemoveAllListeners();
    }

    public void SetRoomId(string roomId)
    {
        _roomId = roomId;
    }

    public void SetRoomVisibility(RoomVisibility roomVisibility)
    {
        _roomVisibility = roomVisibility;

        if (roomVisibility == RoomVisibility.LOCKED)
        {
            _accessImage.sprite = privateImage;
        }
    }

    public void SetRoomName(string roomName)
    {
        _roomName.text = roomName;
    }

    public void SetRoomAmount(int amount, int maxPlayers)
    {
        _roomAmount.text = $"{amount}/{maxPlayers}";
    }
    
    private void OnRoomButtonClicked()
    {
        if (_roomVisibility == RoomVisibility.LOCKED)
        {
            PasswordPopupManager passwordPopupManager = Instantiate(passwordPopup);
            passwordPopupManager.OnJoinButtonPressed += JoinRoom;
            
            passwordPopupManager.OnBackPressed += () =>
            {
                _onPasswordPopupClose?.Invoke();
            };
        }
        else
        {
            JoinRoom("");
        }
    }

    private async void JoinRoom(string password)
    {
        HttpJoinRoomRequest httpJoinRoomRequest = new HttpJoinRoomRequest()
        {
            Password = password,
        };
        
        await HttpApiManager.Instance.HttpRoomService.JoinRoom(httpJoinRoomRequest, _roomId, CancellationToken.None);
    }
    
    public void SetOnPopupClosedCallback(Action onPasswordPopupClosed)
    {
        _onPasswordPopupClose = onPasswordPopupClosed;
    }
}
