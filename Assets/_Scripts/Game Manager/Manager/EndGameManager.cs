using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class EndGameManager : MonoBehaviour
{
    [SerializeField] HUDController hUDController;
    private ColorAdjustments colorAdjustments;
    public bool isMyPlayerDefeated = false;

    void OnEnable()
    {
        SocketApiManager.Instance.SocketEndGameService.OnPlayerDefeat += HandlePlayerDefeat;
        //SocketApiManager.Instance.SocketEndGameService.OnPlayerWin += HandlePlayerWin;

    }
    void OnDisable()
    {
        SocketApiManager.Instance.SocketEndGameService.OnPlayerDefeat -= HandlePlayerDefeat;
        //SocketApiManager.Instance.SocketEndGameService.OnPlayerWin -= HandlePlayerWin;
    }


    void HandlePlayerDefeat(SocketPlayerDefeatResponse response)
    {  
        for (int i = 0; i < response.IDs.Count; i++)
        {
            if (response.IDs[i] == PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
            {
                isMyPlayerDefeated = true;
                break;
            }
        }
        if (!isMyPlayerDefeated)
        {
            for (int i = 0; i < response.IDs.Count; i++)
            {
                GameObject entity = GameManager.Instance.GetGameObject(response.IDs[i]);
                if (entity != null)
                {
                    Destroy(entity);
                }
            }
        }
    }


}
