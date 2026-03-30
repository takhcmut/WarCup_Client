using UnityEngine;

public class PlayerFactory : MonoBehaviour
{   

    GameObject PlayerGameObject;

    public GameObject CreatePlayer (PlayerType playerType)
    {
        
        switch (playerType)
        {
            case PlayerType.Tanker:
                {
                    PlayerGameObject = Resources.Load<PlayerData>("Player/AssasinPlayer").modelPrefab;
                    PlayerGameObject.AddComponent<TankerPlayer>();
                    break;
                }
            case PlayerType.Assasin:
                {
                    PlayerGameObject = Resources.Load<PlayerData>("Player/AssasinPlayer").modelPrefab;
                    PlayerGameObject.AddComponent<AssasinPlayer>();
                    break;
                }

            case PlayerType.Sniper:
                {
                    PlayerGameObject = Resources.Load<PlayerData>("Player/AssasinPlayer").modelPrefab;
                    PlayerGameObject.AddComponent<SniperPlayer>();
                    break;
                }
            case PlayerType.Wizard:
                {
                    PlayerGameObject = Resources.Load<PlayerData>("Player/AssasinPlayer").modelPrefab;
                    PlayerGameObject.AddComponent<WizardPlayer>();
                    break;
                }
        }


        if (PlayerGameObject) // if return player has been assigned prefab
            return PlayerGameObject;
        else
            return null;
    }

}

