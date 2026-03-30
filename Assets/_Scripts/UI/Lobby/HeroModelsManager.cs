using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeroModelsManager : MonoBehaviour
{
    [Header("Champion Models")]
    [SerializeField] private List<GameObject> redModels;
    [SerializeField] private List<GameObject> blueModels;
    [SerializeField] private List<GameObject> greenModels;
    [SerializeField] private List<GameObject> yellowModels;
    
    [Header("Ready Button")]
    [SerializeField] private Button readyButton;
    
    [Header("Toggle Group")]
    [SerializeField] private RadioButtonManager championToggleGroup;
    
    private List<List<GameObject>> _championModels;
    private readonly Vector3 _spawnPosition= new Vector3(-8.46959209f,-14.5599766f,0.734507084f);
    private GameObject _currentModel;
    private int _currentIndex;
    private int _playerSlot;

    void Awake()
    {
        _championModels = new List<List<GameObject>>();
        
        _championModels.Add(redModels);
        _championModels.Add(blueModels);
        _championModels.Add(greenModels);
        _championModels.Add(yellowModels);
    }

    void OnEnable()
    {
        championToggleGroup.OnSelected += OnHeroSelected;
        SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeSuccess += OnLobbyInitializeSuccess;
        
        readyButton.onClick.AddListener(OnReadyButtonClick);
    }

    void OnDisable()
    {
        championToggleGroup.OnSelected -= OnHeroSelected;
        SocketApiManager.Instance.SocketLobbyService.OnLobbyInitializeSuccess -= OnLobbyInitializeSuccess;
        
        readyButton.onClick.RemoveAllListeners();
    }

    void OnHeroSelected(string index)
    {
        int newIndex = short.Parse(index);
        
        if (_currentModel != null)
        {
            if (newIndex != _currentIndex)
            {
                Instantiate(_championModels[_playerSlot][newIndex], _spawnPosition, _currentModel.transform.rotation);
            }
        }
        else
        {
            readyButton.interactable = true;
            Instantiate(_championModels[_playerSlot][newIndex], _spawnPosition, _currentModel.transform.rotation);
        }
        
        SocketApiManager.Instance.SocketLobbyService.SendPickingRequest((short)newIndex);
        
        _currentIndex = newIndex;
    }
    
    private void OnLobbyInitializeSuccess(SocketLobbyResponse response)
    {
        List<SocketPlayerLobbyResponse> players = response.Players;
        for (int i = 0; i < players.Count; i++)
        {
            if (response.Players[i].Username == PlayerInformationManager.Instance.PlayerAuthInformation.Username)
            {
                _playerSlot = response.Players[i].Slot;
                break;
            }
        }
    }

    private void OnReadyButtonClick()
    {
        SocketApiManager.Instance.SocketLobbyService.SendReadyRequest();
    }
}
