using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChampionCardManager : MonoBehaviour
{
     [SerializeField] private Image championImage;
     [SerializeField] private TMP_Text championNameText;
     [SerializeField] private TMP_Text playerNameText;
     [SerializeField] private Image readyIcon;
     [SerializeField] private Sprite readySprite;
     [SerializeField] private GameObject shadow;
     
     public void SetChampionData(ChampionData championData)
     { 
          championImage.sprite = championData.ChampionSprite;
          championNameText.text = championData.ChampionName;
     }

     public void SetPlayerName(string playerName)
     {
          playerNameText.text = playerName;
     }

     public void SetMainPlayerCard()
     {
          shadow.SetActive(true);
     }

     public void SetReady()
     {
          readyIcon.sprite = readySprite;
     }
}