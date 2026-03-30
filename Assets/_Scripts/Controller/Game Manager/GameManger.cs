using UnityEngine;

public class GameManger : MonoBehaviour
{
    public static PlayerFactory playerFactory;
    PlayerType playerType = PlayerType.Assasin;  //Playertype nay se nhan input tu lobby dua vao
    [SerializeField] Vector3 playerSpawnPosition = new Vector3(-70, 0, -2);

    
    private void Awake()
    {
        playerFactory = GetComponent<PlayerFactory>();
        SpawnPlayer(playerType);
    }

    void SpawnPlayer (PlayerType playerType)
    {
        Instantiate(playerFactory.CreatePlayer(playerType), playerSpawnPosition, Quaternion.identity);
    }
}
