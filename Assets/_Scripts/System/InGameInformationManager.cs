using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class InGameInformationManager : MonoBehaviour
{
    public short PlayerSlot {get; private set;}
    public string PlayerID {get; private set;}
    public short ChampionType {get; private set;}
    public float ChampionSpeed {get; private set;}
    public float PlayerAttackRange {get; private set;}
    public float PlayerAttackSpeed {get; private set; }
    public bool IsAttack {get; set;}
    
    public TaskCompletionSource<bool> GetIngameDataCompleteSource = new TaskCompletionSource<bool>();
    
    void Start()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapSuccess += OnLoadMapSuccess;
            SocketApiManager.Instance.SocketSyncAttributeService.OnSyncAttributeReceived += OnGetPlayerAttibuteSuccess;
        }
    }
    
    void OnDestroy()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapSuccess -= OnLoadMapSuccess;
            SocketApiManager.Instance.SocketSyncAttributeService.OnSyncAttributeReceived -= OnGetPlayerAttibuteSuccess;
        }
    }
    
    public void ClearPlayerInGameInformation()
    {
        PlayerSlot = -1;
        PlayerID = "";
        ChampionType = -1;
        ChampionSpeed = -1;
        PlayerAttackRange = -1;
        PlayerAttackSpeed = -1;
        IsAttack = false;
    }

    private void OnGetPlayerAttibuteSuccess(SocketSyncAttributeResponse response)
    {
        ChampionSpeed = response.MoveSpeed;
        PlayerAttackRange = response.Range;
        PlayerAttackSpeed = response.AttackSpeed;
        IsAttack = true;
    }

    private void OnLoadMapSuccess(SocketLoadMapResponse response)
    {
        PlayerSlot = response.
            Players.
            Find(p => 
                p.Username == PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Username).Slot;
        PlayerID = response.
            Players.
            Find(p => 
                p.Username == PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Username).ID;
        ChampionType = response.
            Players.
            Find(p => 
                p.Username == PlayerInformationManager.Instance.AuthInformationManager.PlayerAuthInformation.Username).ChampionType;
        
        if (GetIngameDataCompleteSource.Task.IsCompleted)
        {
            GetIngameDataCompleteSource = new TaskCompletionSource<bool>();
        }
        
        GetIngameDataCompleteSource.TrySetResult(true);
    }
}