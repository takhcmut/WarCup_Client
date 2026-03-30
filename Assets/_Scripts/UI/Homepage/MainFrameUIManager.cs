using System.Collections.Generic;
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
    
    void Start()
    {
        createRoomButton.onClick.AddListener(OnCreateButtonClicked);
        randomButton.onClick.AddListener(OnRandomButtonClicked);
        joinButton.onClick.AddListener(OnJoinButtonClicked);
    }

    void OnDestroy()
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
}
