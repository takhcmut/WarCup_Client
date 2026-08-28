using TMPro;
using UnityEngine;

public class PlayerTagManager : MonoBehaviour
{
    [SerializeField] private TMP_Text playerName;
    
    void Start()
    {
        playerName.text = PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Username;
    }
}
