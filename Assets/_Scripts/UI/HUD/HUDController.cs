using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HUDController : MonoBehaviour
{
    [SerializeField] private List<Sprite> skills;
    [SerializeField] private TMP_Text gold;
    [SerializeField] private Image skillImage;

    [SerializeField] private RotateController engine1;
    [SerializeField] private RotateController engine2;

    [SerializeField] private GameObject _HUD_Respawn;

    [SerializeField] private float skillCooldownTime;
    [SerializeField] private Image skillCooldownBox;
    [SerializeField] private TMP_Text skillCooldownText;
    [SerializeField] private Button skillButton;

    [SerializeField] private EndGameUI endGameUI;

    public GameObject HUD_Respawn
    {
        get { return _HUD_Respawn; }
        set { _HUD_Respawn = value; }
    }

    [SerializeField] private GameObject _HUD_Announcement;
    public GameObject HUD_Announcement
    {
        get { return _HUD_Announcement; }
        set { _HUD_Announcement = value; }
    }

    [SerializeField] private TacticTypeManager tacticTypeManager;

    public TacticType TacticType => tacticTypeManager.TacticType;

    //Ping
    public TextMeshProUGUI pingUI;
    private long RequestTimeStamp;

    //Minion Attribute
    [SerializeField] private List<Image> minionCoolDownUI;
    [SerializeField] private List<TMP_Text> minionCostText;

    void OnEnable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapSuccess += LoadSkillImage;
            SocketApiManager.Instance.SocketSyncAttributeService.OnSyncAttributeReceived += OnGetPlayerAttibuteSuccess;
            SocketApiManager.Instance.SocketIncomeService.OnReceiveGoldSuccess += OnReceiveGoldSuccess;
            SocketApiManager.Instance.SocketIncomeService.OnInPlayGroundSuccess += OnInsidePlayGround;
            SocketApiManager.Instance.SocketGameStatService.OnPongReceived += SetPingUI;
            SocketApiManager.Instance.SocketMinionService.OnMinionCoolDownSuccess += setCoolDownMinion;
            SocketApiManager.Instance.SocketEndGameService.OnPlayerWin += endGameUI.ShowVictory;
            SocketApiManager.Instance.SocketEndGameService.OnPlayerLose += endGameUI.ShowDefeat;
            SocketApiManager.Instance.SocketActionService.OnReceiveSkillCastSuccess += StartSkillCooldown;

        }
    }

    void OnDisable()
    {
        if (SocketApiManager.Instance != null)
        {
            SocketApiManager.Instance.SocketLoadMapService.OnLoadMapSuccess -= LoadSkillImage;
            SocketApiManager.Instance.SocketSyncAttributeService.OnSyncAttributeReceived -= OnGetPlayerAttibuteSuccess;
            SocketApiManager.Instance.SocketIncomeService.OnReceiveGoldSuccess -= OnReceiveGoldSuccess;
            SocketApiManager.Instance.SocketIncomeService.OnInPlayGroundSuccess -= OnInsidePlayGround;
            SocketApiManager.Instance.SocketGameStatService.OnPongReceived -= SetPingUI;
            SocketApiManager.Instance.SocketMinionService.OnMinionCoolDownSuccess -= setCoolDownMinion;
            SocketApiManager.Instance.SocketActionService.OnReceiveSkillCastSuccess -= StartSkillCooldown;
            SocketApiManager.Instance.SocketEndGameService.OnPlayerWin -= endGameUI.ShowVictory;
            SocketApiManager.Instance.SocketEndGameService.OnPlayerLose -= endGameUI.ShowDefeat;
        }
    }

    void Start()
    {
        StartCoroutine(sendPingRequest());
    }

    void Update()
    {
        ChangeTacticType();
    }

    private void OnGetPlayerAttibuteSuccess(SocketSyncAttributeResponse response)
    {
        gold.text = response.InitGold.ToString();
        skillCooldownTime = response.SkillCooldown;

        for (int i = 0; i < response.MinionCosts.Count; i++)
        {
            minionCostText[i].text = response.MinionCostDictionary[(short)i].ToString();
        }
    }

    private void OnReceiveGoldSuccess(SocketGoldResponse response)
    {
        gold.text = response.GoldAmount.ToString();
    }

    private void OnInsidePlayGround(SocketInPlayGroundResponse response)
    {
        if (response.IsInside)
        {
            engine1.IsRotate = true;
            engine2.IsRotate = true;
        }
        else
        {
            engine1.IsRotate = false;
            engine2.IsRotate = false;
        }
    }

    private void ChangeTacticType()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            tacticTypeManager.ChangeTacticType();
        }
    }

    IEnumerator sendPingRequest()
    {
        while (true)
        {
            if (SocketApiManager.Instance != null)
            {
                SocketApiManager.Instance.SocketGameStatService.SendPingRequest();
                RequestTimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }
            yield return new WaitForSeconds(3f);
        }
    }

    void SetPingUI(SocketPongResponse response)
    {
        long responseTimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        long ping = responseTimeStamp - RequestTimeStamp;
        pingUI.text = $"{ping}ms";
    }

    private async void LoadSkillImage(SocketLoadMapResponse response)
    {
        await PlayerInformationManager.Instance.InGameInformationManager.GetIngameDataCompleteSource.Task;
        skillImage.sprite = skills[PlayerInformationManager.Instance.InGameInformationManager.ChampionType];
    }

    private void setCoolDownMinion(SocketMinionCoolDownResponse response)
    {
        if (response == null)
        {
            Debug.LogError("Received minion cooldown response is null");
            return;
        }

        Image MinionCoolDownImage = minionCoolDownUI[response.troopType];
        Debug.Log($"Minion Cooldown: {response.coolDownTime} for troop type: {response.troopType}");
        if (response.coolDownTime > 0)
        {
            MinionCoolDownImage.gameObject.SetActive(true);
            MinionCoolDownImage.fillAmount = 1f;
            StartCoroutine(CoolDownMinion(MinionCoolDownImage, response.coolDownTime));
        }
        else
        {
            MinionCoolDownImage.gameObject.SetActive(false);
        }
    }
    
    IEnumerator CoolDownMinion(Image minionImage, short maxCoolDown)
    {
        float currentTime = 0f;
        float fillAmount = 1f / maxCoolDown;

        while (currentTime < maxCoolDown)
        {
            currentTime += Time.deltaTime;
            minionImage.fillAmount -= fillAmount * Time.deltaTime;
            yield return null;
        }

        minionImage.fillAmount = 0f;
        minionImage.gameObject.SetActive(false);
    }

    public void StartSkillCooldown(SocketCastSkillResponse anbuiresponse)
    {
        if (anbuiresponse.AttackerID == PlayerInformationManager.Instance.InGameInformationManager.PlayerID)
        {
            if (skillCooldownTime <= 0f) return;
            StopCoroutine(nameof(SkillCooldownRoutine));
            StartCoroutine(SkillCooldownRoutine(skillCooldownTime));
            GameManager.Instance.IsOnCooldown = true;
        }
    }

    private IEnumerator SkillCooldownRoutine(float cooldownTime)
    {
        float currentTime = cooldownTime;

        // Bật UI & khóa nút
        skillCooldownBox.gameObject.SetActive(true);
        skillCooldownBox.fillAmount = cooldownTime; // max = cooldown ban đầu
        skillCooldownText.gameObject.SetActive(true);
        skillCooldownText.text = Mathf.CeilToInt(currentTime).ToString();
        skillButton.interactable = false;

        while (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;

            // Fill bằng thời gian còn lại
            skillCooldownBox.fillAmount = Mathf.Max(0f, currentTime);

            // Cập nhật text
            skillCooldownText.text = Mathf.CeilToInt(Mathf.Max(0f, currentTime)).ToString();

            yield return null;
        }

        // Hết cooldown → tắt UI & mở nút
        skillCooldownBox.fillAmount = 0f;
        skillCooldownBox.gameObject.SetActive(false);
        skillCooldownText.gameObject.SetActive(false);
        skillButton.interactable = true;
        
        GameManager.Instance.IsOnCooldown = false;
    }
}