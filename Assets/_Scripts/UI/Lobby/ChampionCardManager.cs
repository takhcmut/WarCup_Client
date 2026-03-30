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
     
     public void SetChampionData(ChampionData championData)
     { 
          championImage.sprite = championData.ChampionSprite;
          championNameText.text = championData.ChampionName;
     }

     public void SetPlayerName(string playerName)
     {
          playerNameText.text = playerName;
     }

     public void SetMainPlayerName()
     {
          playerNameText.fontSize = 40;
          playerNameText.color = Color.white;
     }

     public void SetReady()
     {
          readyIcon.sprite = readySprite;
     }
}