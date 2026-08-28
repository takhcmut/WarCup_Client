using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System;
using UnityEngine.UIElements;

public class RespawnManager : MonoBehaviour
{
    [SerializeField] HUDController hUDController;
    [SerializeField] Volume volume;
    private ColorAdjustments colorAdjustments;

    void OnEnable()
    {
        SocketApiManager.Instance.SocketRespawnService.OnReceiverEntityDie += HandleEntityDie;
        SocketApiManager.Instance.SocketRespawnService.OnReceivePlayerRespawnTime += HandlePlayerRespawnTime;
        SocketApiManager.Instance.SocketRespawnService.OnReceivePlayerRespawn += HandlePlayerRespawn;
    }

    void OnDisable()
    {
        SocketApiManager.Instance.SocketRespawnService.OnReceiverEntityDie -= HandleEntityDie;
        SocketApiManager.Instance.SocketRespawnService.OnReceivePlayerRespawnTime -= HandlePlayerRespawnTime;
        SocketApiManager.Instance.SocketRespawnService.OnReceivePlayerRespawn -= HandlePlayerRespawn;
    }

    void Start()
    {
        if (volume.profile.TryGet(out colorAdjustments))
        {
            colorAdjustments.saturation.value = 0;
        }
    }

    void HandleEntityDie(SocketEntityDieResponse response)
    {
        GameObject entity = GameManager.Instance.GetGameObject(response.ID);
        if (entity != null)
        {
            if (response.ID.StartsWith("troop"))
            {
                MouseManager.Instance.removeMinionFromList(entity);
                Destroy(entity.GetComponent<IDController>());
                Destroy(entity.GetComponent<BoxCollider>());
                Destroy(entity.GetComponent<MovementController>());
                Destroy(entity.GetComponentInChildren<HPController>().gameObject);
                entity.transform.GetChild(0).gameObject.SetActive(false);
                entity.transform.GetChild(1).gameObject.SetActive(false);
                Destroy(entity, 2f);
            }
            else if (response.ID.StartsWith("tower"))
            {
                //Handle tower destruction
                Destroy(entity.GetComponent<IDController>());
                Destroy(entity.GetComponent<BoxCollider>());
                Destroy(entity.GetComponentInChildren<HPController>().gameObject);
                entity.transform.GetChild(0).gameObject.SetActive(false);
                entity.transform.GetChild(2).gameObject.SetActive(false);

            }
            else if (response.ID.StartsWith("gold_mine_"))
            {
                Destroy(entity);
            }
            else
            {
                if (response.ID == PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
                {
                    entity.GetComponent<PlayerController>().enabled = false;
                }
                hUDController.HUD_Announcement.GetComponentInChildren<TextMeshProUGUI>().text = entity.GetComponentInChildren<TextMeshProUGUI>().text + " has been killed!";
                entity.transform.GetChild(0).gameObject.SetActive(false);
                entity.GetComponentInChildren<UnityEngine.UI.Slider>().gameObject.SetActive(false);
                entity.GetComponent<BoxCollider>().enabled = false;
                entity.GetComponent<MovementController>().enabled = false;
                StartCoroutine(AnnouncementCountdown(2f));
            }
            // Trigger death animation
            if (entity.GetComponent<AnimationController>() != null)
            {
                entity.GetComponent<AnimationController>().Die();
            }
        }
    }
    
    void HandlePlayerRespawnTime(SocketPlayerRespawnTimeResponse response)
    {
        StartCoroutine(Countdown(response.respawnTime));
    }
    
    void HandlePlayerRespawn(SocketPlayerRespawnResponse response)
    {
        GameObject champion = GameManager.Instance.GetGameObject(response.playerID);
        if (champion != null)
        {
            champion.transform.position = new Vector3(response.x, 0, response.z);
            champion.transform.rotation = Quaternion.Euler(0, response.rotate, 0);
            if (response.playerID == PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
            {
                champion.GetComponent<PlayerController>().enabled = true;
            }
            champion.GetComponent<BoxCollider>().enabled = true;
            champion.GetComponent<MovementController>().enabled = true;
            champion.GetComponent<AnimationController>().Respawn();
            Transform HP_Bar = champion.transform.GetChild(champion.transform.childCount - 1);
            Transform slider = HP_Bar.GetChild(0);
            slider.gameObject.SetActive(true);

        }
    }

    IEnumerator Countdown(short seconds)
    {
        hUDController.HUD_Respawn.SetActive(true);
        colorAdjustments.saturation.value = -100;

        while (seconds > 0)
        {
            hUDController.HUD_Respawn.GetComponentInChildren<TextMeshProUGUI>().text = "YOU WILL BE RESPWANED IN " + seconds + " SECONDS";
            yield return new WaitForSeconds(1f);
            seconds--;
        }
        hUDController.HUD_Respawn.GetComponentInChildren<TextMeshProUGUI>().text = "";
        hUDController.HUD_Respawn.SetActive(false);
        colorAdjustments.saturation.value = 0;
    }

    IEnumerator AnnouncementCountdown(float seconds)
    {
        hUDController.HUD_Announcement.SetActive(true);
        yield return new WaitForSeconds(seconds);
        hUDController.HUD_Announcement.SetActive(false);
    }
}
