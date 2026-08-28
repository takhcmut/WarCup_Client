using System;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.Serialization;

public class HPManager : MonoBehaviour
{
    [SerializeField] private HPController _PlayerHPController;
    public HPController PlayerHpController => _PlayerHPController;
    
    [SerializeField] private HPController _BurgHPController;
    public HPController BurgHPController => _BurgHPController;
    
    void OnEnable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketHpService.OnReceiveHealthUpdate += UpdatePlayerHP;
            SocketApiManager.Instance.SocketRespawnService.OnReceivePlayerRespawn += ReloadPlayerHP;
        }
    }

    private void OnDisable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketHpService.OnReceiveHealthUpdate -= UpdatePlayerHP;
            SocketApiManager.Instance.SocketRespawnService.OnReceivePlayerRespawn -= ReloadPlayerHP;
        }
    }

    // HEALTH UPDATE
    private void UpdatePlayerHP(SocketHealthResponse response)
    {
        if (response.TargetID == PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
        {
            _PlayerHPController.SetHP(response.NewHealth);
        }

        // Handle health update for a specific entity
        GameObject entity = GameManager.Instance.GetGameObject(response.TargetID);
        
        if (entity != null || (entity.activeInHierarchy == true && entity.activeSelf == true))
        {   
            if (response.TargetID.StartsWith("burg") && entity.GetComponent<BuildingController>() != null)
            {
                _BurgHPController.SetHP(response.NewHealth);
            }
               
            HPController hpController = entity.GetComponentInChildren<HPController>();
            if (hpController != null && hpController.gameObject.activeInHierarchy && hpController.gameObject.activeSelf)
            {
                hpController.SetHP(response.NewHealth);
            }
        }
    }

    //SET MAX HP AFTER RESPWAWN
    private void ReloadPlayerHP(SocketPlayerRespawnResponse response)
    {
        // UPDATE HUD HP BAR
        if (response.playerID == PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
        {
            if (_PlayerHPController.maxHP == -9999 || _PlayerHPController.maxHP == response.maxHP)
            {
                _PlayerHPController.SetHP(response.maxHP);
            }
        }

        // UPDATE CHAMPION HP BAR
        GameObject champion = GameManager.Instance.GetGameObject(response.playerID);
        if (champion != null)
        {
            if (champion.GetComponentInChildren<HPController>().maxHP == -9999 || champion.GetComponentInChildren<HPController>().maxHP == response.maxHP)
            {
                champion.GetComponentInChildren<HPController>().SetHP(response.maxHP);
            }
        }
    }
}
